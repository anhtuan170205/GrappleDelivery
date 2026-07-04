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

        [Header("Carry Rules")]
        [SerializeField] private float carrySpringFrequency = 7.5f;
        [SerializeField] private float carryDampingRatio = 0.9f;
        [SerializeField] private float carryMaxForce = 900f;
        [SerializeField] private float carryBreakDistance = 3.2f;
        [SerializeField] private float carryPickupVelocityRetention = 0.35f;
        [SerializeField] private float dropInheritedVelocityBlend = 0.15f;
        [SerializeField] private float throwInheritedVelocityBlend = 0.25f;
        [SerializeField] private float carriedImpactDamageMultiplier = 0.35f;
        [SerializeField] private float carriedMovePenaltyPerMass = 0.12f;
        [SerializeField] private float carryReactionMultiplier = 0.12f;
        [SerializeField] private float carryMaxReactionForce = 60f;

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
        public float DamageTaken => Mathf.Max(0f, MaxDurability - Durability);
        public float CarryMoveMultiplier => Mathf.Clamp(1f / (1f + body.mass * carriedMovePenaltyPerMass), 0.62f, 1f);

        private LevelController level;
        private Rigidbody2D body;
        private Collider2D packageCollider;
        private TargetJoint2D carryJoint;
        private PlayerController carrier;
        private Collider2D ignoredCarrierCollider;
        private float activeImpactDamageMultiplier;
        private SpriteRenderer spriteRenderer;
        private Color healthyColor;

        private void Awake()
        {
            level = LevelController.Instance;
            body = GetComponent<Rigidbody2D>();
            packageCollider = GetComponent<Collider2D>();
            carryJoint = GetComponent<TargetJoint2D>();
            if (carryJoint == null)
            {
                carryJoint = gameObject.AddComponent<TargetJoint2D>();
            }

            carryJoint.enabled = false;
            carryJoint.autoConfigureTarget = false;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                healthyColor = spriteRenderer.color;
            }

            ApplyTuning();
            ApplyCarryJointTuning();
            Durability = MaxDurability;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
            if (spriteRenderer != null && DamageTaken <= 0f)
            {
                healthyColor = spriteRenderer.color;
            }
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
            carrySpringFrequency = Mathf.Max(0.1f, carrySpringFrequency);
            carryDampingRatio = Mathf.Clamp(carryDampingRatio, 0f, 1f);
            carryMaxForce = Mathf.Max(0f, carryMaxForce);
            carryBreakDistance = Mathf.Max(0f, carryBreakDistance);
            carryPickupVelocityRetention = Mathf.Clamp01(carryPickupVelocityRetention);
            dropInheritedVelocityBlend = Mathf.Clamp01(dropInheritedVelocityBlend);
            throwInheritedVelocityBlend = Mathf.Clamp01(throwInheritedVelocityBlend);
            carriedImpactDamageMultiplier = Mathf.Max(0f, carriedImpactDamageMultiplier);
            carriedMovePenaltyPerMass = Mathf.Max(0f, carriedMovePenaltyPerMass);
            carryReactionMultiplier = Mathf.Max(0f, carryReactionMultiplier);
            carryMaxReactionForce = Mathf.Max(0f, carryMaxReactionForce);
            fragileMassMultiplier = Mathf.Max(0.01f, fragileMassMultiplier);
            fragileDurabilityMultiplier = Mathf.Max(0.01f, fragileDurabilityMultiplier);
            fragileImpactThresholdMultiplier = Mathf.Max(0.01f, fragileImpactThresholdMultiplier);
            fragileDamageMultiplier = Mathf.Max(0.01f, fragileDamageMultiplier);

            var attachedBody = GetComponent<Rigidbody2D>();
            if (attachedBody != null)
            {
                ApplyTuning(attachedBody);
            }

            var attachedCarryJoint = GetComponent<TargetJoint2D>();
            if (attachedCarryJoint != null)
            {
                ApplyCarryJointTuning(attachedCarryJoint);
            }
        }

        private void OnDisable()
        {
            SetCarrierCollisionIgnored(null, false);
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

            var carryPosition = CalculateCarryPosition();
            carryJoint.target = carryPosition;

            if (carryBreakDistance > 0f && Vector2.Distance(body.position, carryPosition) > carryBreakDistance)
            {
                Drop(body.linearVelocity);
                return;
            }

            ApplyCarryReactionToCarrier();
        }

        public void Carry(PlayerController newCarrier)
        {
            if (State == PackageState.Destroyed || State == PackageState.Delivered)
            {
                return;
            }

            carrier = newCarrier;
            State = PackageState.Carried;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity *= carryPickupVelocityRetention;
            body.angularVelocity *= carryPickupVelocityRetention;
            SetCarrierCollisionIgnored(newCarrier, true);
            ApplyCarryJointTuning();
            carryJoint.target = CalculateCarryPosition();
            carryJoint.enabled = true;
            body.WakeUp();
            level?.ReportPackagePickedUp(this);
        }

        public void Drop(Vector2 inheritedVelocity)
        {
            if (State != PackageState.Carried)
            {
                return;
            }

            var previousCarrier = carrier;
            DisableCarryJoint();
            SetCarrierCollisionIgnored(null, false);
            carrier = null;
            State = inheritedVelocity.sqrMagnitude > movingStateSpeed * movingStateSpeed ? PackageState.Sliding : PackageState.Idle;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity = Vector2.Lerp(body.linearVelocity, inheritedVelocity, dropInheritedVelocityBlend);
            previousCarrier?.ClearCarriedPackage(this);
            level?.ReportPackageDropped(this);
        }

        public void Throw(Vector2 inheritedVelocity, Vector2 direction)
        {
            if (State != PackageState.Carried)
            {
                return;
            }

            var previousCarrier = carrier;
            DisableCarryJoint();
            SetCarrierCollisionIgnored(null, false);
            carrier = null;
            State = PackageState.Thrown;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity = Vector2.Lerp(body.linearVelocity, inheritedVelocity, throwInheritedVelocityBlend);
            body.AddForce(direction.normalized * throwForce, ForceMode2D.Impulse);
            previousCarrier?.ClearCarriedPackage(this);
            level?.ReportPackageThrown(this);
        }

        public void MarkDelivered()
        {
            DetachFromCarrier();
            State = PackageState.Delivered;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;
        }

        public void ApplyHazardDamage(float damage, string reason, bool destroyImmediately)
        {
            if (State == PackageState.Destroyed || State == PackageState.Delivered)
            {
                return;
            }

            if (destroyImmediately)
            {
                DestroyPackage(reason);
                return;
            }

            ApplyDamage(Mathf.Max(0f, damage), reason);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (State == PackageState.Destroyed || State == PackageState.Delivered)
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

            var damageMultiplier = State == PackageState.Carried
                ? activeImpactDamageMultiplier * carriedImpactDamageMultiplier
                : activeImpactDamageMultiplier;
            ApplyDamage((impactSpeed - ImpactDamageThreshold) * damageMultiplier, "Package dented by impact.");
        }

        public void DestroyPackage(string reason)
        {
            if (State == PackageState.Destroyed)
            {
                return;
            }

            DetachFromCarrier();
            State = PackageState.Destroyed;
            Durability = 0f;
            body.bodyType = RigidbodyType2D.Dynamic;

            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.28f, 0.23f, 0.18f);
            }

            level?.Fail(reason);
            level?.ReportPackageDestroyed(reason);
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

        private void ApplyCarryJointTuning()
        {
            ApplyCarryJointTuning(carryJoint);
        }

        private void ApplyCarryJointTuning(TargetJoint2D targetJoint)
        {
            targetJoint.autoConfigureTarget = false;
            targetJoint.maxForce = carryMaxForce;
            targetJoint.frequency = carrySpringFrequency;
            targetJoint.dampingRatio = carryDampingRatio;
        }

        private void ApplyCarryReactionToCarrier()
        {
            if (carrier == null || carryJoint == null || !carryJoint.enabled || carryReactionMultiplier <= 0f)
            {
                return;
            }

            var reactionForce = -carryJoint.GetReactionForce(Time.fixedDeltaTime) * carryReactionMultiplier;
            if (carryMaxReactionForce > 0f)
            {
                reactionForce = Vector2.ClampMagnitude(reactionForce, carryMaxReactionForce);
            }

            carrier.ApplyCarryReaction(reactionForce);
        }

        private void UpdateMotionState()
        {
            if (State == PackageState.Delivered || State == PackageState.Destroyed || State == PackageState.Thrown)
            {
                return;
            }

            State = body.linearVelocity.sqrMagnitude > movingStateSpeed * movingStateSpeed ? PackageState.Sliding : PackageState.Idle;
        }

        private void ApplyDamage(float damage, string reason)
        {
            if (damage <= 0f)
            {
                return;
            }

            Durability = Mathf.Max(0f, Durability - damage);
            UpdateDamageVisual();

            if (Durability <= 0f)
            {
                DestroyPackage(reason + " Package destroyed. Press R to reset.");
                return;
            }

            level?.ReportPackageDamaged(this, damage, reason);
        }

        private Vector2 CalculateCarryPosition()
        {
            if (carrier == null)
            {
                return body.position;
            }

            var aim = carrier.AimDirection;
            return (Vector2)carrier.transform.position + Vector2.up * carryOffset.y + aim * carryOffset.x;
        }

        private void DisableCarryJoint()
        {
            if (carryJoint != null)
            {
                carryJoint.enabled = false;
            }
        }

        private void DetachFromCarrier()
        {
            DisableCarryJoint();
            SetCarrierCollisionIgnored(null, false);
            carrier?.ClearCarriedPackage(this);
            carrier = null;
        }

        private void SetCarrierCollisionIgnored(PlayerController player, bool ignored)
        {
            if (packageCollider == null)
            {
                return;
            }

            if (!ignored)
            {
                if (ignoredCarrierCollider != null)
                {
                    Physics2D.IgnoreCollision(packageCollider, ignoredCarrierCollider, false);
                    ignoredCarrierCollider = null;
                }

                return;
            }

            var carrierCollider = player != null ? player.GetComponent<Collider2D>() : null;
            if (carrierCollider == null)
            {
                return;
            }

            if (ignoredCarrierCollider != null && ignoredCarrierCollider != carrierCollider)
            {
                Physics2D.IgnoreCollision(packageCollider, ignoredCarrierCollider, false);
            }

            ignoredCarrierCollider = carrierCollider;
            Physics2D.IgnoreCollision(packageCollider, ignoredCarrierCollider, true);
        }

        private void UpdateDamageVisual()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            var damagePercent = MaxDurability > 0f ? Mathf.Clamp01(DamageTaken / MaxDurability) : 1f;
            spriteRenderer.color = Color.Lerp(healthyColor, new Color(1f, 0.36f, 0.18f), damagePercent);
        }
    }
}
