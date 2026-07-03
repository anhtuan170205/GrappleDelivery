using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class DeliveryZone : MonoBehaviour
    {
        private LevelController level;

        private void Awake()
        {
            level = LevelController.Instance;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryDeliver(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryDeliver(other);
        }

        private void TryDeliver(Collider2D other)
        {
            var package = other.GetComponentInParent<Package>();
            if (package != null)
            {
                level?.DeliverPackage(package);
            }
        }
    }
}
