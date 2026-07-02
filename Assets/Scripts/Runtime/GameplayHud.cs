using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class GameplayHud : MonoBehaviour
    {
        private LevelController level;
        private GUIStyle boxStyle;
        private GUIStyle titleStyle;

        private void Start()
        {
            level = LevelController.Instance;
        }

        private void OnGUI()
        {
            if (level == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(new Rect(16f, 16f, 410f, 185f), boxStyle);
            GUILayout.Label("Grapple Delivery", titleStyle);
            GUILayout.Label("A/D move  Space jump  Mouse aim  LMB grapple");
            GUILayout.Label("E pickup/drop  Q or RMB throw  R reset");
            GUILayout.Space(6f);
            GUILayout.Label($"State: {level.State}");
            GUILayout.Label($"Time: {level.ElapsedSeconds:0.0}s   Grapples: {level.GrappleCount}");

            if (level.Package != null)
            {
                GUILayout.Label($"Package: {level.Package.PackageType} / {level.Package.State}   Durability: {level.Package.Durability:0}/{level.Package.MaxDurability:0}");
            }

            GUILayout.Label(level.StatusMessage);
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (boxStyle != null)
            {
                return;
            }

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(12, 12, 10, 10)
            };

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }
    }
}
