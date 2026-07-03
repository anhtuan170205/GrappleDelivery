using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class FanZone : MonoBehaviour
    {
        [SerializeField] private Vector2 force = new Vector2(18f, 24f);
        [SerializeField] private float cycleSeconds = 3f;
        [SerializeField] private float activeFraction = 0.68f;
        [SerializeField] private string fanMessage = "Fan lift is active: ride the gust or shield the package.";

        private LevelController level;
        private SpriteRenderer spriteRenderer;
        private Color baseColor;
        private float nextMessageAt;

        private bool IsActive
        {
            get
            {
                if (cycleSeconds <= 0f)
                {
                    return true;
                }

                return Mathf.Repeat(Time.time, cycleSeconds) <= cycleSeconds * activeFraction;
            }
        }

        private void Awake()
        {
            level = LevelController.Instance;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }

            var fanCollider = GetComponent<Collider2D>();
            fanCollider.isTrigger = true;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
        }

        private void Update()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            var color = baseColor;
            color.a = IsActive ? 0.48f : 0.18f;
            spriteRenderer.color = color;
        }

        private void OnValidate()
        {
            cycleSeconds = Mathf.Max(0f, cycleSeconds);
            activeFraction = Mathf.Clamp01(activeFraction);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsActive)
            {
                return;
            }

            var body = other.attachedRigidbody;
            if (body == null || body.bodyType != RigidbodyType2D.Dynamic)
            {
                return;
            }

            body.AddForce(force, ForceMode2D.Force);

            if (Time.time >= nextMessageAt)
            {
                level?.ReportHazard(fanMessage);
                nextMessageAt = Time.time + 1.25f;
            }
        }
    }
}
