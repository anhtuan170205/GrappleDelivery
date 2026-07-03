using System.Collections.Generic;
using UnityEngine;

namespace GrappleDelivery.Runtime
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class Hazard : MonoBehaviour
    {
        [SerializeField] private bool failPlayer = true;
        [SerializeField] private float packageDamage = 55f;
        [SerializeField] private bool destroyPackageImmediately;
        [SerializeField] private float repeatDamageSeconds = 0.35f;
        [SerializeField] private string playerFailMessage = "Courier hit a hazard. Press R to reset.";
        [SerializeField] private string packageDamageMessage = "Package clipped a hazard.";

        private readonly Dictionary<Package, float> nextPackageDamageAt = new Dictionary<Package, float>();
        private LevelController level;

        private void Awake()
        {
            level = LevelController.Instance;
            var hazardCollider = GetComponent<Collider2D>();
            hazardCollider.isTrigger = true;
        }

        private void Start()
        {
            level ??= LevelController.Instance;
        }

        private void OnValidate()
        {
            packageDamage = Mathf.Max(0f, packageDamage);
            repeatDamageSeconds = Mathf.Max(0.05f, repeatDamageSeconds);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            ApplyHazard(other, true);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            ApplyHazard(other, false);
        }

        private void ApplyHazard(Collider2D other, bool entered)
        {
            var package = other.GetComponentInParent<Package>();
            if (package != null)
            {
                TryDamagePackage(package);
                return;
            }

            if (entered && failPlayer && other.GetComponentInParent<PlayerController>() != null)
            {
                level?.Fail(playerFailMessage);
            }
        }

        private void TryDamagePackage(Package package)
        {
            if (package.State == PackageState.Destroyed || package.State == PackageState.Delivered)
            {
                return;
            }

            if (nextPackageDamageAt.TryGetValue(package, out var nextTime) && Time.time < nextTime)
            {
                return;
            }

            nextPackageDamageAt[package] = Time.time + repeatDamageSeconds;
            package.ApplyHazardDamage(packageDamage, packageDamageMessage, destroyPackageImmediately);
        }
    }
}
