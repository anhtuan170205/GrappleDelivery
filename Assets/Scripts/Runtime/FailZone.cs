using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class FailZone : MonoBehaviour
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
            if (other.GetComponentInParent<PlayerController>() != null)
            {
                level?.Fail("Courier fell into the blocked street. Press R to reset.");
                return;
            }

            var package = other.GetComponentInParent<Package>();
            if (package != null)
            {
                package.DestroyPackage("Package lost below the rooftops. Press R to reset.");
            }
        }
    }
}
