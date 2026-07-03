using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Package package;
        [SerializeField] private float packageBlend = 0.35f;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0.8f, -10f);
        [SerializeField] private float followSpeed = 4f;

        private void Start()
        {
            player ??= FindFirstObjectByType<PlayerController>();
            package ??= FindFirstObjectByType<Package>();
        }

        private void OnValidate()
        {
            packageBlend = Mathf.Clamp01(packageBlend);
            followSpeed = Mathf.Max(0f, followSpeed);
        }

        private void LateUpdate()
        {
            if (player == null)
            {
                return;
            }

            var target = player.transform.position;
            if (package != null)
            {
                target = Vector3.Lerp(player.transform.position, package.transform.position, packageBlend);
            }

            var desiredPosition = new Vector3(target.x, target.y, 0f) + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * followSpeed);
        }
    }
}
