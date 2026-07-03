using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class GameplayHud : MonoBehaviour
    {
        private LevelController level;
        private GUIStyle boxStyle;
        private GUIStyle titleStyle;
        private GUIStyle resultStyle;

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

            GUILayout.BeginArea(new Rect(16f, 16f, 440f, level.HasResult ? 330f : 225f), boxStyle);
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
            GUILayout.Label(level.ReactionMessage);

            if (level.HasResult)
            {
                DrawResult(level.Result);
            }

            GUILayout.EndArea();
        }

        private void DrawResult(DeliveryResult result)
        {
            GUILayout.Space(8f);
            GUILayout.Label($"{result.Title}  Rating: {BuildRating(result.Rating)}  Score: {result.Score}", resultStyle);
            GUILayout.Label($"Completion Time: {result.TimeSeconds:0.0}s");
            GUILayout.Label($"Grapples Used: {result.GrappleCount}");
            GUILayout.Label($"Package Damage: {result.DamageTaken:0} ({result.DamagePercent * 100f:0}%)");
            GUILayout.Label($"{Checklist(result.QuickDelivery)} Fast delivery");
            GUILayout.Label($"{Checklist(result.LowGrapple)} Few grapples");
            GUILayout.Label($"{Checklist(result.CleanPackage)} Package intact");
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

            resultStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
        }

        private static string Checklist(bool passed)
        {
            return passed ? "[x]" : "[ ]";
        }

        private static string BuildRating(int rating)
        {
            rating = Mathf.Clamp(rating, 0, 4);
            return new string('*', rating).PadRight(4, '-');
        }
    }
}
