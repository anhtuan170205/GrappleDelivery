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

        public LevelState State { get; private set; } = LevelState.Ready;
        public float StartedAt { get; private set; }
        public float FinishedAt { get; private set; }
        public int GrappleCount { get; private set; }
        public string StatusMessage { get; private set; } = "Deliver the package to the green zone.";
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
        }

        public void DeliverPackage(Package package)
        {
            if (State == LevelState.Delivered || State == LevelState.Failed)
            {
                return;
            }

            if (package.State == PackageState.Destroyed)
            {
                StatusMessage = "Rejected: the package is destroyed.";
                return;
            }

            State = LevelState.Delivered;
            FinishedAt = Time.time;
            package.MarkDelivered();
            StatusMessage = "Delivered. Physics, puzzle, and package all survived.";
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
        }

        public void RestartScene()
        {
            State = LevelState.Resetting;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
