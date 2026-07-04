using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BoxVisual : MonoBehaviour
    {
        [SerializeField] private Color color = Color.white;
        [SerializeField] private int sortingOrder;

        private void Awake()
        {
            ApplyNamePresetIfDefault();

            var spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = SpriteFactory.WhiteSprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;

            EnsureUsableColliderSize();
        }

        public void Configure(Color visualColor, int order)
        {
            color = visualColor;
            sortingOrder = order;
        }

        private void ApplyNamePresetIfDefault()
        {
            if (color != Color.white || sortingOrder != 0)
            {
                return;
            }

            switch (gameObject.name)
            {
                case "Courier":
                    color = new Color(0.18f, 0.43f, 0.90f);
                    sortingOrder = 5;
                    break;
                case "Package":
                    color = new Color(1.00f, 0.78f, 0.22f);
                    sortingOrder = 6;
                    break;
                case "Delivery Zone":
                    color = new Color(0.10f, 0.75f, 0.32f, 0.45f);
                    sortingOrder = 2;
                    break;
                case "Start Roof":
                    color = new Color(0.22f, 0.31f, 0.36f);
                    break;
                case "Middle Roof":
                    color = new Color(0.25f, 0.37f, 0.31f);
                    break;
                case "Delivery Roof":
                    color = new Color(0.31f, 0.29f, 0.42f);
                    break;
                case "Tall Wall":
                    color = new Color(0.44f, 0.43f, 0.35f);
                    break;
                case "Grapple Pole":
                    color = new Color(0.45f, 0.28f, 0.24f);
                    break;
                case "Upper Beam":
                    color = new Color(0.50f, 0.34f, 0.24f);
                    break;
                case "Blocked Street":
                    color = new Color(0.18f, 0.19f, 0.22f);
                    break;
                case "Spike Hazard":
                    color = new Color(0.92f, 0.14f, 0.17f, 0.82f);
                    sortingOrder = 3;
                    break;
                case "Fan Lift":
                    color = new Color(0.28f, 0.82f, 0.95f, 0.42f);
                    sortingOrder = 2;
                    break;
            }
        }

        private void EnsureUsableColliderSize()
        {
            var boxCollider = GetComponent<BoxCollider2D>();
            if (boxCollider == null || boxCollider.size.sqrMagnitude > 0.01f)
            {
                return;
            }

            boxCollider.size = Vector2.one;
        }
    }
}
