using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float GroundCheckDistance = 0.72f;

        [SerializeField] private float moveAcceleration = 48f;
        [SerializeField] private float maxSpeed = 7.5f;
        [SerializeField] private float airControlMultiplier = 0.55f;
        [SerializeField] private float jumpImpulse = 12f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private float grappleRange = 13f;

        private LevelController level;
        private Rigidbody2D body;
        private DistanceJoint2D grappleJoint;
        private LineRenderer grappleLine;
        private LineRenderer aimLine;
        private SpriteRenderer aimMarker;
        private Package carriedPackage;
        private float lastGroundedAt = float.NegativeInfinity;
        private float lastJumpPressedAt = float.NegativeInfinity;
        private float invalidGrappleFeedbackUntil;
        private Vector2 lastAimPoint;

        public Vector2 AimDirection
        {
            get
            {
                var world = GameplayInput.MouseWorldPosition();
                var direction = world - (Vector2)transform.position;
                return direction.sqrMagnitude > 0.01f ? direction.normalized : Vector2.right;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            level = LevelController.Instance;

            grappleJoint = GetComponent<DistanceJoint2D>();
            if (grappleJoint == null)
            {
                grappleJoint = gameObject.AddComponent<DistanceJoint2D>();
            }

            grappleJoint.enabled = false;
            grappleJoint.autoConfigureDistance = false;
            grappleJoint.enableCollision = true;

            grappleLine = CreateLine("Grapple Line", 0.05f, Color.white, new Color(1f, 0.87f, 0.28f));
            grappleLine.enabled = false;
            aimLine = CreateLine("Aim Line", 0.025f, new Color(1f, 1f, 1f, 0.38f), new Color(1f, 1f, 1f, 0.38f));

            var markerObject = new GameObject("Grapple Aim Marker");
            markerObject.transform.SetParent(transform);
            markerObject.transform.localScale = new Vector3(0.18f, 0.18f, 1f);
            aimMarker = markerObject.AddComponent<SpriteRenderer>();
            aimMarker.sprite = SpriteFactory.WhiteSprite;
            aimMarker.sortingOrder = 9;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
        }

        private void Update()
        {
            if (level == null)
            {
                return;
            }

            var grounded = IsGrounded();
            if (grounded)
            {
                lastGroundedAt = Time.time;
            }

            if (GameplayInput.WasPressed(GameplayInputAction.Restart))
            {
                level.RestartScene();
                return;
            }

            if (level.State == LevelState.Delivered || level.State == LevelState.Failed)
            {
                return;
            }

            if (GameplayInput.WasPressed(GameplayInputAction.Jump))
            {
                lastJumpPressedAt = Time.time;
            }

            if (GameplayInput.WasPressed(GameplayInputAction.Grapple))
            {
                TryAttachGrapple();
            }

            if (GameplayInput.WasReleased(GameplayInputAction.Grapple))
            {
                ReleaseGrapple();
            }

            if (GameplayInput.WasPressed(GameplayInputAction.Interact))
            {
                TogglePackageCarry();
            }

            if (GameplayInput.WasPressed(GameplayInputAction.Throw))
            {
                ThrowPackage();
            }

            UpdateAimFeedback();
            UpdateGrappleLine();
        }

        private void FixedUpdate()
        {
            if (level == null || level.State == LevelState.Delivered || level.State == LevelState.Failed)
            {
                return;
            }

            TryConsumeBufferedJump();

            var move = GameplayInput.ReadMove();
            if (Mathf.Abs(move) > 0.01f)
            {
                level.StartRun();
            }

            var control = IsGrounded() || grappleJoint.enabled ? 1f : airControlMultiplier;
            var activeMaxSpeed = maxSpeed;
            if (carriedPackage != null)
            {
                var carryMoveMultiplier = carriedPackage.CarryMoveMultiplier;
                control *= carryMoveMultiplier;
                activeMaxSpeed *= carryMoveMultiplier;
            }

            body.AddForce(new Vector2(move * moveAcceleration * control, 0f));
            body.linearVelocity = new Vector2(Mathf.Clamp(body.linearVelocity.x, -activeMaxSpeed, activeMaxSpeed), body.linearVelocity.y);
        }

        public void ClearCarriedPackage(Package package)
        {
            if (carriedPackage == package)
            {
                carriedPackage = null;
            }
        }

        public void ApplyCarryReaction(Vector2 force)
        {
            body.AddForce(force, ForceMode2D.Force);
        }

        private LineRenderer CreateLine(string lineName, float width, Color startColor, Color endColor)
        {
            var lineObject = new GameObject(lineName);
            lineObject.transform.SetParent(transform);
            var line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = width;
            line.endWidth = width;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = startColor;
            line.endColor = endColor;
            line.sortingOrder = 8;
            return line;
        }

        private void TryAttachGrapple()
        {
            var aim = AimDirection;
            var hits = Physics2D.RaycastAll(transform.position, aim, grappleRange);
            System.Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

            for (var i = 0; i < hits.Length; i++)
            {
                var hit = hits[i];
                if (ShouldIgnoreGrappleHit(hit))
                {
                    continue;
                }

                var target = hit.collider.GetComponent<GrappleSurface>();
                if (target == null || !IsOnGrappleLayer(hit.collider))
                {
                    ShowInvalidGrapple(hit.point, "Blocked: aim at a highlighted grapple surface.");
                    return;
                }

                level.RegisterGrapple();
                grappleJoint.connectedBody = null;
                grappleJoint.connectedAnchor = hit.point;
                grappleJoint.distance = Vector2.Distance(transform.position, hit.point);
                grappleJoint.enabled = true;
                grappleLine.enabled = true;
                lastAimPoint = hit.point;
                return;
            }

            ShowInvalidGrapple((Vector2)transform.position + aim * grappleRange, "No grapple surface in range.");
        }

        private void ReleaseGrapple()
        {
            grappleJoint.enabled = false;
            grappleLine.enabled = false;
        }

        private void UpdateGrappleLine()
        {
            if (!grappleJoint.enabled)
            {
                return;
            }

            grappleLine.SetPosition(0, transform.position);
            grappleLine.SetPosition(1, grappleJoint.connectedAnchor);
        }

        private void UpdateAimFeedback()
        {
            var aim = AimDirection;
            var point = (Vector2)transform.position + aim * grappleRange;
            var valid = false;
            var blocked = false;
            var hits = Physics2D.RaycastAll(transform.position, aim, grappleRange);
            System.Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

            for (var i = 0; i < hits.Length; i++)
            {
                var hit = hits[i];
                if (ShouldIgnoreGrappleHit(hit))
                {
                    continue;
                }

                point = hit.point;
                valid = hit.collider.GetComponent<GrappleSurface>() != null && IsOnGrappleLayer(hit.collider);
                blocked = !valid;
                break;
            }

            if (Time.time < invalidGrappleFeedbackUntil)
            {
                aimLine.startColor = Color.red;
                aimLine.endColor = Color.red;
                aimMarker.color = Color.red;
                point = lastAimPoint;
            }
            else if (valid)
            {
                aimLine.startColor = new Color(0.2f, 1f, 0.45f, 0.58f);
                aimLine.endColor = new Color(0.2f, 1f, 0.45f, 0.58f);
                aimMarker.color = new Color(0.2f, 1f, 0.45f, 0.9f);
            }
            else
            {
                var color = blocked ? new Color(1f, 0.74f, 0.2f, 0.62f) : new Color(1f, 1f, 1f, 0.32f);
                aimLine.startColor = color;
                aimLine.endColor = color;
                aimMarker.color = color;
            }

            aimLine.SetPosition(0, transform.position);
            aimLine.SetPosition(1, point);
            aimMarker.transform.position = point;
        }

        private void TryConsumeBufferedJump()
        {
            var jumpBuffered = Time.time - lastJumpPressedAt <= jumpBufferTime;
            var canUseCoyote = Time.time - lastGroundedAt <= coyoteTime;
            if (!jumpBuffered || !canUseCoyote)
            {
                return;
            }

            level.StartRun();
            lastJumpPressedAt = float.NegativeInfinity;
            lastGroundedAt = float.NegativeInfinity;
            body.linearVelocity = new Vector2(body.linearVelocity.x, Mathf.Max(0f, body.linearVelocity.y));
            body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
        }

        private void ShowInvalidGrapple(Vector2 point, string reason)
        {
            lastAimPoint = point;
            invalidGrappleFeedbackUntil = Time.time + 0.28f;
            level.ReportGrappleFailure(reason);
        }

        private bool ShouldIgnoreGrappleHit(RaycastHit2D hit)
        {
            return hit.collider == null ||
                   hit.collider.gameObject == gameObject ||
                   hit.collider.isTrigger ||
                   hit.collider.GetComponent<Package>() != null;
        }

        private bool IsOnGrappleLayer(Collider2D collider)
        {
            return level != null && (level.GrappleLayerMask.value & (1 << collider.gameObject.layer)) != 0;
        }

        private void TogglePackageCarry()
        {
            if (carriedPackage != null)
            {
                carriedPackage.Drop(body.linearVelocity);
                carriedPackage = null;
                return;
            }

            var package = level.Package;
            if (package == null || package.State == PackageState.Destroyed || package.State == PackageState.Delivered)
            {
                return;
            }

            if (Vector2.Distance(transform.position, package.transform.position) > 1.8f)
            {
                return;
            }

            level.StartRun();
            carriedPackage = package;
            package.Carry(this);
        }

        private void ThrowPackage()
        {
            if (carriedPackage == null)
            {
                return;
            }

            level.StartRun();
            var package = carriedPackage;
            carriedPackage = null;
            package.Throw(body.linearVelocity, AimDirection);
        }

        private bool IsGrounded()
        {
            var hits = Physics2D.RaycastAll(transform.position, Vector2.down, GroundCheckDistance);
            for (var i = 0; i < hits.Length; i++)
            {
                var hit = hits[i];
                if (hit.collider == null || hit.collider.gameObject == gameObject || hit.collider.isTrigger)
                {
                    continue;
                }

                return true;
            }

            return false;
        }
    }
}
