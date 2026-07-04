using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class KenneyCharacterAnimator : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D targetBody;
        [SerializeField] private float walkFrameSeconds = 0.14f;
        [SerializeField] private float walkSpeedThreshold = 0.15f;
        [SerializeField] private float jumpSpeedThreshold = 0.55f;

        private SpriteRenderer spriteRenderer;
        private Sprite idleSprite;
        private Sprite walkASprite;
        private Sprite walkBSprite;
        private Sprite jumpSprite;
        private Sprite hitSprite;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnValidate()
        {
            walkFrameSeconds = Mathf.Max(0.03f, walkFrameSeconds);
            walkSpeedThreshold = Mathf.Max(0f, walkSpeedThreshold);
            jumpSpeedThreshold = Mathf.Max(0f, jumpSpeedThreshold);
        }

        private void Update()
        {
            if (targetBody == null || spriteRenderer == null)
            {
                return;
            }

            var velocity = targetBody.linearVelocity;
            if (Mathf.Abs(velocity.x) > walkSpeedThreshold)
            {
                spriteRenderer.flipX = velocity.x < 0f;
            }

            if (Mathf.Abs(velocity.y) > jumpSpeedThreshold)
            {
                spriteRenderer.sprite = jumpSprite != null ? jumpSprite : idleSprite;
                return;
            }

            if (Mathf.Abs(velocity.x) > walkSpeedThreshold)
            {
                var useSecondFrame = Mathf.FloorToInt(Time.time / walkFrameSeconds) % 2 == 0;
                spriteRenderer.sprite = useSecondFrame && walkBSprite != null ? walkBSprite : walkASprite;
                return;
            }

            spriteRenderer.sprite = idleSprite;
        }

        public void Configure(
            Rigidbody2D body,
            Sprite idle,
            Sprite walkA,
            Sprite walkB,
            Sprite jump,
            Sprite hit)
        {
            targetBody = body;
            idleSprite = idle;
            walkASprite = walkA;
            walkBSprite = walkB;
            jumpSprite = jump;
            hitSprite = hit;

            spriteRenderer ??= GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = idleSprite;
            }
        }
    }
}
