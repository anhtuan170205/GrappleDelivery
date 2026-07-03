using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrappleDelivery.Runtime
{
    public sealed class LevelController : MonoBehaviour
    {
        private const string GrappleLayerName = "Grappleable";

        public static LevelController Instance { get; private set; }

        [SerializeField] private Vector2 gravity = new Vector2(0f, -18f);
        [SerializeField] private PlayerController player;
        [SerializeField] private Package package;
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private float quickDeliverySeconds = 35f;
        [SerializeField] private int lowGrappleTarget = 5;
        [SerializeField] private float cleanDamageLimit = 1f;

        public LevelState State { get; private set; } = LevelState.Ready;
        public float StartedAt { get; private set; }
        public float FinishedAt { get; private set; }
        public int GrappleCount { get; private set; }
        public string StatusMessage { get; private set; } = "Deliver the package to the green zone.";
        public string ReactionMessage { get; private set; } = "The courier union is watching.";
        public DeliveryResult Result { get; private set; }
        public bool HasResult { get; private set; }
        public Package Package => package;
        public PlayerController Player => player;
        public int GrappleLayer { get; private set; } = -1;
        public LayerMask GrappleLayerMask { get; private set; }

        public float ElapsedSeconds
        {
            get
            {
                if (State == LevelState.Ready)
                {
                    return 0f;
                }

                if (State == LevelState.Delivered || State == LevelState.Failed)
                {
                    return Mathf.Max(0f, FinishedAt - StartedAt);
                }

                return Mathf.Max(0f, Time.time - StartedAt);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"Multiple {nameof(LevelController)} instances are active. Using {name}.", this);
            }

            Instance = this;
            Physics2D.gravity = gravity;
            GrappleLayer = LayerMask.NameToLayer(GrappleLayerName);
            GrappleLayerMask = GrappleLayer >= 0 ? 1 << GrappleLayer : Physics2D.AllLayers;
        }

        private void Start()
        {
            player ??= FindFirstObjectByType<PlayerController>();
            package ??= FindFirstObjectByType<Package>();
            sceneCamera ??= Camera.main;

            if (sceneCamera != null)
            {
                sceneCamera.orthographic = true;
                sceneCamera.orthographicSize = 6.5f;
                sceneCamera.backgroundColor = new Color(0.42f, 0.71f, 0.90f);
            }
        }

        private void OnValidate()
        {
            quickDeliverySeconds = Mathf.Max(1f, quickDeliverySeconds);
            lowGrappleTarget = Mathf.Max(0, lowGrappleTarget);
            cleanDamageLimit = Mathf.Max(0f, cleanDamageLimit);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void StartRun()
        {
            if (State != LevelState.Ready)
            {
                return;
            }

            State = LevelState.Active;
            StartedAt = Time.time;
            StatusMessage = "Route active: keep the package intact.";
            ReactionMessage = "Momentum is now legally your responsibility.";
        }

        public void RegisterGrapple()
        {
            StartRun();
            GrappleCount++;
        }

        public void ReportGrappleFailure(string reason)
        {
            StartRun();
            StatusMessage = reason;
            ReactionMessage = "That hook declined the assignment.";
        }

        public void DeliverPackage(Package package)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            if (package.State == PackageState.Destroyed)
            {
                ReportDeliveryRejected("Rejected: the package is destroyed.");
                return;
            }

            State = LevelState.Delivered;
            FinishedAt = Time.time;
            package.MarkDelivered();
            Result = DeliveryScore.Calculate(
                true,
                ElapsedSeconds,
                GrappleCount,
                package.DamageTaken,
                package.MaxDurability,
                quickDeliverySeconds,
                lowGrappleTarget,
                cleanDamageLimit);
            HasResult = true;
            StatusMessage = "Delivered. Physics, puzzle, and package all survived.";
            ReactionMessage = Result.CleanPackage ? "Client says: somehow, still in one piece." : "Client says: we can buff that out. Probably.";
        }

        public void Fail(string reason)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            State = LevelState.Failed;
            FinishedAt = Time.time;
            StatusMessage = reason;
            var damageTaken = package != null ? package.DamageTaken : 0f;
            var maxDurability = package != null ? package.MaxDurability : 100f;
            Result = DeliveryScore.Calculate(
                false,
                ElapsedSeconds,
                GrappleCount,
                damageTaken,
                maxDurability,
                quickDeliverySeconds,
                lowGrappleTarget,
                cleanDamageLimit);
            HasResult = true;
            ReactionMessage = "Dispatch has filed this under learning experience.";
        }

        public void RestartScene()
        {
            State = LevelState.Resetting;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReportPackagePickedUp(Package package)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = "Package secured. Now make the bad route look intentional.";
            ReactionMessage = package.PackageType == PackageType.Fragile ? "Fragile means dramatic, not optional." : "Box acquired. Confidence mildly increased.";
        }

        public void ReportPackageDropped(Package package)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = "Package dropped back into physics.";
            ReactionMessage = "The floor is helping with delivery now.";
        }

        public void ReportPackageThrown(Package package)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = "Package thrown. Catching it is still part of the job.";
            ReactionMessage = "A bold interpretation of courier service.";
        }

        public void ReportPackageDamaged(Package package, float damage, string reason)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = reason;
            ReactionMessage = $"Package took {damage:0} damage. The receipt just got nervous.";
        }

        public void ReportPackageDestroyed(string reason)
        {
            StatusMessage = reason;
            ReactionMessage = "Customer satisfaction has left the rooftop.";
        }

        public void ReportDeliveryRejected(string reason)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = reason;
            ReactionMessage = "The green zone is picky, but fair.";
        }

        public void ReportHazard(string message)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            StartRun();
            StatusMessage = message;
        }
    }
}
