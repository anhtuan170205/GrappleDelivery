using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Package : MonoBehaviour
    {
        [Header("Type")]
        [SerializeField] private PackageType packageType = PackageType.Normal;

        [Header("Physics")]
        [SerializeField] private float mass = 1f;
        [SerializeField] private float linearDamping = 0.18f;
        [SerializeField] private float angularDamping = 0.05f;
        [SerializeField] private Vector2 carryOffset = new Vector2(0.85f, 0.15f);
        [SerializeField] private float throwForce = 12f;
        [SerializeField] private float movingStateSpeed = 0.35f;

        [Header("Durability")]
        [SerializeField] private float maxDurability = 100f;
        [SerializeField] private float impactDamageThreshold = 8.5f;
        [SerializeField] private float impactDamageMultiplier = 12f;

        [Header("Fragile Package Modifiers")]
        [SerializeField] private float fragileMassMultiplier = 0.75f;
        [SerializeField] private float fragileDurabilityMultiplier = 0.45f;
        [SerializeField] private float fragileImpactThresholdMultiplier = 0.62f;
        [SerializeField] private float fragileDamageMultiplier = 1.35f;

        public PackageState State { get; private set; } = PackageState.Idle;
        public PackageType PackageType => packageType;
        public float Durability { get; private set; }
        public float MaxDurability { get; private set; }
        public float ImpactDamageThreshold { get; private set; }

        private LevelController level;
        private Rigidbody2D body;
        private PlayerController carrier;
        private float activeImpactDamageMultiplier;

        private void Awake()
        {
            level = LevelController.Instance;
            body = GetComponent<Rigidbody2D>();
            ApplyTuning();
            Durability = MaxDurability;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
        }

        private void OnValidate()
        {
            maxDurability = Mathf.Max(1f, maxDurability);
            impactDamageThreshold = Mathf.Max(0.1f, impactDamageThreshold);
            impactDamageMultiplier = Mathf.Max(0f, impactDamageMultiplier);
            mass = Mathf.Max(0.01f, mass);
            linearDamping = Mathf.Max(0f, linearDamping);
            angularDamping = Mathf.Max(0f, angularDamping);
            throwForce = Mathf.Max(0f, throwForce);
            movingStateSpeed = Mathf.Max(0.01f, movingStateSpeed);
            fragileMassMultiplier = Mathf.Max(0.01f, fragileMassMultiplier);
            fragileDurabilityMultiplier = Mathf.Max(0.01f, fragileDurabilityMultiplier);
            fragileImpactThresholdMultiplier = Mathf.Max(0.01f, fragileImpactThresholdMultiplier);
            fragileDamageMultiplier = Mathf.Max(0.01f, fragileDamageMultiplier);

            var attachedBody = GetComponent<Rigidbody2D>();
            if (attachedBody != null)
            {
                ApplyTuning(attachedBody);
            }
        }

        private void FixedUpdate()
        {
            if (State != PackageState.Carried)
            {
                UpdateMotionState();
                return;
            }

            if (carrier == null)
            {
                Drop(body.linearVelocity);
                return;
            }

            var aim = carrier.AimDirection;
            var carryPosition = (Vector2)carrier.transform.position + Vector2.up * carryOffset.y + aim * carryOffset.x;
            body.MovePosition(carryPosition);
        }

        public void Carry(PlayerController newCarrier)
        {
            if (State == PackageState.Destroyed || State == PackageState.Delivered)
            {
                return;
            }

            carrier = newCarrier;
            State = PackageState.Carried;
            body.bodyType = RigidbodyType2D.Kinematic;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }

        public void Drop(Vector2 inheritedVelocity)
        {
            if (State != PackageState.Carried)
            {
                return;
            }

            carrier = null;
            State = inheritedVelocity.sqrMagnitude > movingStateSpeed * movingStateSpeed ? PackageState.Sliding : PackageState.Idle;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity = inheritedVelocity;
        }

        public void Throw(Vector2 inheritedVelocity, Vector2 direction)
        {
            if (State != PackageState.Carried)
            {
                return;
            }

            carrier = null;
            State = PackageState.Thrown;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity = inheritedVelocity;
            body.AddForce(direction.normalized * throwForce, ForceMode2D.Impulse);
        }

        public void MarkDelivered()
        {
            carrier?.ClearCarriedPackage(this);
            carrier = null;
            State = PackageState.Delivered;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (State == PackageState.Destroyed || State == PackageState.Delivered || State == PackageState.Carried)
            {
                return;
            }

            var impactSpeed = collision.relativeVelocity.magnitude;
            if (State == PackageState.Thrown)
            {
                State = PackageState.Sliding;
            }

            if (impactSpeed < ImpactDamageThreshold)
            {
                return;
            }

            Durability -= (impactSpeed - ImpactDamageThreshold) * activeImpactDamageMultiplier;
            if (Durability <= 0f)
            {
                DestroyPackage("Package destroyed by impact. Press R to reset.");
            }
        }

        public void DestroyPackage(string reason)
        {
            if (State == PackageState.Destroyed)
            {
                return;
            }

            carrier?.ClearCarriedPackage(this);
            carrier = null;
            State = PackageState.Destroyed;
            Durability = 0f;
            body.bodyType = RigidbodyType2D.Dynamic;

            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.28f, 0.23f, 0.18f);
            }

            level?.Fail(reason);
        }

        private void ApplyTuning()
        {
            ApplyTuning(body);
        }

        private void ApplyTuning(Rigidbody2D targetBody)
        {
            var isFragile = packageType == PackageType.Fragile;
            targetBody.mass = mass * (isFragile ? fragileMassMultiplier : 1f);
            targetBody.linearDamping = linearDamping;
            targetBody.angularDamping = angularDamping;
            MaxDurability = maxDurability * (isFragile ? fragileDurabilityMultiplier : 1f);
            ImpactDamageThreshold = impactDamageThreshold * (isFragile ? fragileImpactThresholdMultiplier : 1f);
            activeImpactDamageMultiplier = impactDamageMultiplier * (isFragile ? fragileDamageMultiplier : 1f);
        }

        private void UpdateMotionState()
        {
            if (State == PackageState.Delivered || State == PackageState.Destroyed || State == PackageState.Thrown)
            {
                return;
            }

            State = body.linearVelocity.sqrMagnitude > movingStateSpeed * movingStateSpeed ? PackageState.Sliding : PackageState.Idle;
        }
    }
}
