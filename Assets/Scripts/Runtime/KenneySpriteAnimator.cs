using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class KenneySpriteAnimator : MonoBehaviour
    {
        [SerializeField] private float frameSeconds = 0.16f;
        [SerializeField] private float rotationDegreesPerSecond;

        private SpriteRenderer spriteRenderer;
        private Sprite[] frames;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnValidate()
        {
            frameSeconds = Mathf.Max(0.03f, frameSeconds);
        }

        private void Update()
        {
            if (rotationDegreesPerSecond != 0f)
            {
                transform.Rotate(0f, 0f, rotationDegreesPerSecond * Time.deltaTime);
            }

            if (spriteRenderer == null || frames == null || frames.Length == 0)
            {
                return;
            }

            var index = Mathf.FloorToInt(Time.time / Mathf.Max(0.03f, frameSeconds)) % frames.Length;
            if (frames[index] != null)
            {
                spriteRenderer.sprite = frames[index];
            }
        }

        public void Configure(float secondsPerFrame, float degreesPerSecond, params Sprite[] animationFrames)
        {
            frameSeconds = Mathf.Max(0.03f, secondsPerFrame);
            rotationDegreesPerSecond = degreesPerSecond;
            frames = animationFrames;

            spriteRenderer ??= GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && frames != null && frames.Length > 0 && frames[0] != null)
            {
                spriteRenderer.sprite = frames[0];
            }
        }
    }
}
