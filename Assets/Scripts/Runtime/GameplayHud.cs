using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public sealed class GameplayHud : MonoBehaviour
    {
        private LevelController level;
        private GUIStyle boxStyle;
        private GUIStyle titleStyle;
        private GUIStyle labelStyle;
        private GUIStyle messageStyle;
        private GUIStyle resultStyle;
        private Texture2D panelTexture;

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

            var width = Mathf.Clamp(Screen.width - 24f, 280f, 340f);
            var height = level.HasResult ? 272f : 156f;

            GUILayout.BeginArea(new Rect(12f, 12f, width, height), boxStyle);
            GUILayout.Label("Grapple Delivery", titleStyle);
            GUILayout.Label("A/D move  Space jump  LMB grapple  R reset", labelStyle);
            GUILayout.Space(4f);
            GUILayout.Label($"{level.State}   {level.ElapsedSeconds:0.0}s   Grapples {level.GrappleCount}", labelStyle);

            if (level.Package != null)
            {
                GUILayout.Label($"Package {level.Package.PackageType} / {level.Package.State}   {level.Package.Durability:0}/{level.Package.MaxDurability:0}", labelStyle);
            }

            GUILayout.Label(level.StatusMessage, messageStyle);
            GUILayout.Label(level.ReactionMessage, messageStyle);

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
            GUILayout.Label($"Time {result.TimeSeconds:0.0}s   Grapples {result.GrappleCount}", labelStyle);
            GUILayout.Label($"Damage {result.DamageTaken:0} ({result.DamagePercent * 100f:0}%)", labelStyle);
            GUILayout.Label($"{Checklist(result.QuickDelivery)} Fast delivery", labelStyle);
            GUILayout.Label($"{Checklist(result.LowGrapple)} Few grapples", labelStyle);
            GUILayout.Label($"{Checklist(result.CleanPackage)} Package intact", labelStyle);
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
                padding = new RectOffset(12, 12, 9, 9),
                margin = new RectOffset(0, 0, 0, 0)
            };
            panelTexture = MakeTexture(new Color(0.05f, 0.07f, 0.08f, 0.58f));
            boxStyle.normal.background = panelTexture;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                margin = new RectOffset(0, 0, 0, 2)
            };
            titleStyle.normal.textColor = new Color(0.95f, 1f, 1f, 0.96f);

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = false,
                margin = new RectOffset(0, 0, 0, 1)
            };
            labelStyle.normal.textColor = new Color(0.9f, 0.97f, 1f, 0.92f);

            messageStyle = new GUIStyle(labelStyle)
            {
                wordWrap = true
            };
            messageStyle.normal.textColor = new Color(1f, 1f, 1f, 0.9f);

            resultStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            resultStyle.normal.textColor = new Color(1f, 0.94f, 0.62f, 0.98f);
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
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
