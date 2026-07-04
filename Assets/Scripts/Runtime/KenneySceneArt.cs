using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrappleDelivery.Runtime
{
    [DefaultExecutionOrder(200)]
    public sealed class KenneySceneArt : MonoBehaviour
    {
        private const float PixelsPerUnit = 64f;
        private const string ArtRootName = "Kenney Art";
        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();
        private static readonly Color SoftSky = new Color(0.74f, 0.89f, 0.98f, 1f);
        private static readonly Color FarLayer = new Color(0.82f, 0.93f, 1f, 0.66f);
        private static readonly Color MidLayer = new Color(0.93f, 0.98f, 1f, 0.78f);
        private static readonly Color Shadow = new Color(0.04f, 0.06f, 0.07f, 0.22f);

        private Transform artRoot;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoaded()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BootstrapActiveScene()
        {
            EnsureSceneArt(SceneManager.GetActiveScene());
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureSceneArt(scene);
        }

        private static void EnsureSceneArt(Scene scene)
        {
            if (scene.name != "SampleScene")
            {
                return;
            }

            var gameplayRoot = FindObjectInScene(scene, "Grapple Delivery");
            if (gameplayRoot == null)
            {
                gameplayRoot = new GameObject("Grapple Delivery");
                SceneManager.MoveGameObjectToScene(gameplayRoot, scene);
            }

            if (gameplayRoot.GetComponent<KenneySceneArt>() == null)
            {
                gameplayRoot.AddComponent<KenneySceneArt>();
            }
        }

        private static GameObject FindObjectInScene(Scene scene, string objectName)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var match = FindObjectInChildren(root.transform, objectName);
                if (match != null)
                {
                    return match.gameObject;
                }
            }

            return null;
        }

        private static Transform FindObjectInChildren(Transform root, string objectName)
        {
            if (root.name == objectName)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var match = FindObjectInChildren(root.GetChild(i), objectName);
                if (match != null)
                {
                    return match;
                }
            }

            return null;
        }

        private void Start()
        {
            var existingRoot = GameObject.Find(ArtRootName);
            if (existingRoot != null && existingRoot.scene == gameObject.scene)
            {
                return;
            }

            artRoot = new GameObject(ArtRootName).transform;
            SceneManager.MoveGameObjectToScene(artRoot.gameObject, gameObject.scene);
            ConfigureCamera();
            BuildBackground();
            ApplyExistingObjectArt();
            BuildEnvironmentProps();
            BuildExtraObstacles();
        }

        private static void ConfigureCamera()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = SoftSky;
        }

        private void BuildBackground()
        {
            CreateWorldSprite("Sky Gradient", LoadSkyGradientSprite(), new Vector2(0f, 0f), new Vector2(42f, 18f), -130);
            CreateWorldSprite("Distant Tree Line", LoadSpriteSlice("Backgrounds/background_fade_trees", 0f, 0.58f), new Vector2(0f, -3.55f), new Vector2(34f, 5.8f), -120, FarLayer);
            CreateWorldSprite("Soft Hill Line", LoadSpriteSlice("Backgrounds/background_color_hills", 0f, 0.48f), new Vector2(0f, -5.25f), new Vector2(34f, 4.2f), -110, MidLayer);
        }

        private void ApplyExistingObjectArt()
        {
            ApplyCharacterArt();
            DecoratePackage();
            DecorateHorizontalPlatform("Start Roof");
            DecorateHorizontalPlatform("Middle Roof");
            DecorateHorizontalPlatform("Delivery Roof");
            DecorateVerticalPlatform("Tall Wall");
            DecorateGrappleAnchor();
            DecorateWater("Blocked Street");
            AddChildSprite("Spike Hazard", "Spike Shadow", "Tiles/spikes", new Vector2(1.78f, 0.72f), 5, new Vector2(0.05f, -0.05f), Shadow);
            AddChildSprite("Spike Hazard", "Spike Art", "Tiles/spikes", new Vector2(1.7f, 0.66f), 8);
            DecorateFanLift();
            AddDeliveryArt();
        }

        private void DecoratePackage()
        {
            var package = GameObject.Find("Package");
            if (package == null)
            {
                return;
            }

            HideRenderer(package);
            CreateChildSprite(package.transform, "Package Shadow", "Tiles/block_planks", new Vector2(0.92f, 0.92f), 7, new Vector2(0.05f, -0.05f), Shadow);
            CreateChildSprite(package.transform, "Package Art", "Tiles/block_planks", new Vector2(0.86f, 0.86f), 10, Vector2.zero);
        }

        private void ApplyCharacterArt()
        {
            var player = GameObject.Find("Courier");
            if (player == null)
            {
                return;
            }

            HideRenderer(player);
            CreateChildSprite(
                player.transform,
                "Kenney Character Shadow",
                "Characters/character_green_idle",
                new Vector2(1f, 1.4f),
                8,
                new Vector2(0.05f, -0.06f),
                new Color(0f, 0f, 0f, 0.24f));

            var visual = CreateChildSprite(
                player.transform,
                "Kenney Character Visual",
                "Characters/character_green_idle",
                new Vector2(0.98f, 1.38f),
                11,
                new Vector2(0f, 0.05f));

            var animator = visual.gameObject.AddComponent<KenneyCharacterAnimator>();
            animator.Configure(
                player.GetComponent<Rigidbody2D>(),
                LoadSprite("Characters/character_green_idle"),
                LoadSprite("Characters/character_green_walk_a"),
                LoadSprite("Characters/character_green_walk_b"),
                LoadSprite("Characters/character_green_jump"),
                LoadSprite("Characters/character_green_hit"));
        }

        private void AddDeliveryArt()
        {
            var deliveryZone = GameObject.Find("Delivery Zone");
            if (deliveryZone != null)
            {
                HideRenderer(deliveryZone);
            }

            CreateWorldSprite("Delivery Door Shadow", "Tiles/door_closed", new Vector2(7.1f, -1.2f), new Vector2(0.82f, 1.15f), 5, Shadow);
            CreateWorldSprite("Delivery Door", "Tiles/door_closed", new Vector2(7.05f, -1.15f), new Vector2(0.75f, 1.1f), 8);
            CreateWorldSprite("Delivery Door Top", "Tiles/door_closed_top", new Vector2(7.05f, -0.48f), new Vector2(0.75f, 0.35f), 9);
            var flag = CreateWorldSprite("Delivery Flag", "Tiles/flag_green_a", new Vector2(8.05f, -0.25f), new Vector2(0.78f, 1.35f), 9);
            flag.gameObject.AddComponent<KenneySpriteAnimator>().Configure(
                0.28f,
                0f,
                LoadSprite("Tiles/flag_green_a"),
                LoadSprite("Tiles/flag_green_b"));
        }

        private void BuildEnvironmentProps()
        {
            CreateWorldSprite("Start Hill Back", "Tiles/hill", new Vector2(-7.5f, -2.74f), new Vector2(1.25f, 0.75f), 4, new Color(1f, 1f, 1f, 0.9f));
            CreateWorldSprite("Start Fence A", "Tiles/fence", new Vector2(-7.65f, -2.18f), new Vector2(0.9f, 0.9f), 7);
            CreateWorldSprite("Start Fence B", "Tiles/fence", new Vector2(-6.85f, -2.18f), new Vector2(0.9f, 0.9f), 7);
            CreateWorldSprite("Bush Start", "Tiles/bush", new Vector2(-4.2f, -2.22f), new Vector2(1f, 0.7f), 8);
            CreateWorldSprite("Grass Tuft Start", "Tiles/grass", new Vector2(-5.25f, -2.34f), new Vector2(0.6f, 0.35f), 8);
            CreateWorldSprite("Rock Middle", "Tiles/rock", new Vector2(-0.55f, -0.08f), new Vector2(0.75f, 0.55f), 8);
            CreateWorldSprite("Route Sign", "Tiles/sign_right", new Vector2(5.75f, -1.38f), new Vector2(0.68f, 0.68f), 8);
            CreateWorldSprite("Exit Sign", "Tiles/sign_exit", new Vector2(6.35f, -1.36f), new Vector2(0.78f, 0.78f), 8);
            var torch = CreateWorldSprite("Torch Delivery", "Tiles/torch_on_a", new Vector2(8.55f, -1.18f), new Vector2(0.55f, 0.95f), 9);
            torch.gameObject.AddComponent<KenneySpriteAnimator>().Configure(
                0.18f,
                0f,
                LoadSprite("Tiles/torch_on_a"),
                LoadSprite("Tiles/torch_on_b"));
            CreateWorldSprite("Bridge Cue", "Tiles/bridge_logs", new Vector2(1.15f, 0.05f), new Vector2(1.6f, 0.5f), 7);

            CreateWorldSprite("Coin Route A", "Tiles/coin_gold", new Vector2(-1.2f, 0.55f), new Vector2(0.38f, 0.38f), 10);
            CreateWorldSprite("Coin Route B", "Tiles/coin_gold", new Vector2(0f, 0.9f), new Vector2(0.38f, 0.38f), 10);
            CreateWorldSprite("Coin Route C", "Tiles/coin_gold", new Vector2(1.2f, 1.2f), new Vector2(0.38f, 0.38f), 10);
        }

        private void BuildExtraObstacles()
        {
            CreateWorldSprite("Saw Hazard Shadow", "Enemies/saw_rest", new Vector2(2.4f, 0.23f), new Vector2(0.88f, 0.88f), 6, Shadow);
            var saw = CreateWorldSprite("Saw Hazard", "Enemies/saw_rest", new Vector2(2.35f, 0.28f), new Vector2(0.8f, 0.8f), 10);
            saw.gameObject.AddComponent<KenneySpriteAnimator>().Configure(
                0.08f,
                -220f,
                LoadSprite("Enemies/saw_a"),
                LoadSprite("Enemies/saw_b"),
                LoadSprite("Enemies/saw_rest"));
            var collider = saw.gameObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = Vector2.one;
            saw.gameObject.AddComponent<Hazard>();
        }

        private void DecorateGrappleAnchor()
        {
            DecorateWoodPole("Grapple Pole");
            DecorateWoodBeam("Upper Beam");
        }

        private void DecorateWoodPole(string objectName)
        {
            var target = GameObject.Find(objectName);
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            var visualMinY = bounds.min.y;
            var visualMaxY = bounds.max.y;
            var beam = GameObject.Find("Upper Beam");
            if (beam != null && beam.TryGetComponent<Collider2D>(out var beamCollider))
            {
                visualMaxY = Mathf.Min(visualMaxY, beamCollider.bounds.min.y + 0.03f);
            }

            var visualHeight = Mathf.Max(0.2f, visualMaxY - visualMinY);
            var tileCount = Mathf.Max(3, Mathf.RoundToInt(visualHeight / 0.46f));
            var tileHeight = visualHeight / tileCount;
            var tileWidth = Mathf.Max(0.42f, bounds.size.x + 0.08f);

            for (var i = 0; i < tileCount; i++)
            {
                var y = visualMinY + tileHeight * (i + 0.5f);
                CreateWorldSprite(
                    $"{objectName} Plank {i}",
                    "Tiles/block_planks",
                    new Vector2(bounds.center.x, y),
                    new Vector2(tileWidth, tileHeight + 0.02f),
                    7);
            }
        }

        private void DecorateWoodBeam(string objectName)
        {
            var target = GameObject.Find(objectName);
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            var tileCount = Mathf.Max(4, Mathf.RoundToInt(bounds.size.x / 0.72f));
            var tileWidth = bounds.size.x / tileCount;
            var tileHeight = Mathf.Max(0.38f, bounds.size.y + 0.08f);

            for (var i = 0; i < tileCount; i++)
            {
                var x = bounds.min.x + tileWidth * (i + 0.5f);
                CreateWorldSprite(
                    $"{objectName} Plank {i}",
                    "Tiles/bridge",
                    new Vector2(x, bounds.center.y),
                    new Vector2(tileWidth + 0.03f, tileHeight),
                    8);
            }
        }

        private void DecorateFanLift()
        {
            var target = GameObject.Find("Fan Lift");
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            var windColor = new Color(0.72f, 0.95f, 1f, 0.55f);
            var waveWidth = Mathf.Max(0.9f, bounds.size.x * 0.82f);
            var waveHeight = 0.34f;

            CreateWorldSprite("Fan Wind Low", "Tiles/water_top", new Vector2(bounds.center.x, bounds.min.y + bounds.size.y * 0.28f), new Vector2(waveWidth, waveHeight), 4, windColor);
            CreateWorldSprite("Fan Wind Mid", "Tiles/water_top", new Vector2(bounds.center.x, bounds.min.y + bounds.size.y * 0.52f), new Vector2(waveWidth, waveHeight), 4, windColor);
            CreateWorldSprite("Fan Wind High", "Tiles/water_top", new Vector2(bounds.center.x, bounds.min.y + bounds.size.y * 0.76f), new Vector2(waveWidth, waveHeight), 4, new Color(0.82f, 0.98f, 1f, 0.45f));
        }

        private void DecorateHorizontalPlatform(string objectName)
        {
            var target = GameObject.Find(objectName);
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            CreatePlatformShadow(objectName, bounds);
            var tileCount = Mathf.Max(1, Mathf.RoundToInt(bounds.size.x));
            var tileWidth = bounds.size.x / tileCount;
            var tileHeight = Mathf.Max(0.72f, bounds.size.y);
            for (var i = 0; i < tileCount; i++)
            {
                var spritePath = i == 0
                    ? "Tiles/terrain_grass_block_top_left"
                    : i == tileCount - 1
                        ? "Tiles/terrain_grass_block_top_right"
                        : "Tiles/terrain_grass_block_top";
                var x = bounds.min.x + tileWidth * (i + 0.5f);
                CreateWorldSprite($"{objectName} Tile {i}", spritePath, new Vector2(x, bounds.center.y), new Vector2(tileWidth, tileHeight), 5);
                if (bounds.size.y > 0.72f)
                {
                    CreateWorldSprite(
                        $"{objectName} Dirt {i}",
                        "Tiles/terrain_dirt_block_center",
                        new Vector2(x, bounds.min.y + bounds.size.y * 0.25f),
                        new Vector2(tileWidth, bounds.size.y * 0.5f),
                        4);
                }
            }
        }

        private void DecorateVerticalPlatform(string objectName)
        {
            var target = GameObject.Find(objectName);
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            CreatePlatformShadow(objectName, bounds);
            var tileCount = Mathf.Max(1, Mathf.RoundToInt(bounds.size.y));
            var tileHeight = bounds.size.y / tileCount;
            for (var i = 0; i < tileCount; i++)
            {
                var y = bounds.min.y + tileHeight * (i + 0.5f);
                var spritePath = i == tileCount - 1
                    ? "Tiles/terrain_grass_vertical_top"
                    : i == 0
                        ? "Tiles/terrain_grass_vertical_bottom"
                        : "Tiles/terrain_grass_vertical_middle";
                CreateWorldSprite($"{objectName} Tile {i}", spritePath, new Vector2(bounds.center.x, y), new Vector2(Mathf.Max(0.7f, bounds.size.x), tileHeight), 5);
            }
        }

        private void DecorateWater(string objectName)
        {
            var target = GameObject.Find(objectName);
            if (target == null || !target.TryGetComponent<Collider2D>(out var collider))
            {
                return;
            }

            HideRenderer(target);
            var bounds = collider.bounds;
            var tileCount = Mathf.Max(1, Mathf.RoundToInt(bounds.size.x));
            var tileWidth = bounds.size.x / tileCount;
            for (var i = 0; i < tileCount; i++)
            {
                var x = bounds.min.x + tileWidth * (i + 0.5f);
                CreateWorldSprite($"{objectName} Water {i}", "Tiles/water", new Vector2(x, bounds.center.y), new Vector2(tileWidth, Mathf.Max(0.5f, bounds.size.y)), 1, new Color(0.74f, 0.94f, 1f, 0.9f));
                CreateWorldSprite($"{objectName} Water Top {i}", "Tiles/water_top", new Vector2(x, bounds.max.y + 0.12f), new Vector2(tileWidth, 0.38f), 3, new Color(0.9f, 1f, 1f, 0.95f));
            }
        }

        private void CreatePlatformShadow(string objectName, Bounds bounds)
        {
            CreateWorldSprite(
                $"{objectName} Shadow",
                "Tiles/terrain_dirt_block_center",
                new Vector2(bounds.center.x + 0.07f, bounds.center.y - 0.08f),
                new Vector2(bounds.size.x + 0.14f, bounds.size.y + 0.16f),
                3,
                Shadow);
        }

        private SpriteRenderer AddChildSprite(
            string objectName,
            string childName,
            string spritePath,
            Vector2 worldSize,
            int sortingOrder,
            Vector2 localPosition = default,
            Color? color = null)
        {
            var target = GameObject.Find(objectName);
            if (target == null)
            {
                return null;
            }

            HideRenderer(target);
            return CreateChildSprite(target.transform, childName, spritePath, worldSize, sortingOrder, localPosition, color);
        }

        private SpriteRenderer CreateChildSprite(
            Transform parent,
            string objectName,
            string spritePath,
            Vector2 worldSize,
            int sortingOrder,
            Vector2 localPosition,
            Color? color = null)
        {
            var sprite = LoadSprite(spritePath);
            var visual = new GameObject(objectName);
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.color = color ?? Color.white;
            SetWorldSize(visual.transform, sprite, worldSize);
            return renderer;
        }

        private SpriteRenderer CreateWorldSprite(
            string objectName,
            string spritePath,
            Vector2 position,
            Vector2 worldSize,
            int sortingOrder,
            Color? color = null)
        {
            return CreateWorldSprite(objectName, LoadSprite(spritePath), position, worldSize, sortingOrder, color);
        }

        private SpriteRenderer CreateWorldSprite(
            string objectName,
            Sprite sprite,
            Vector2 position,
            Vector2 worldSize,
            int sortingOrder,
            Color? color = null)
        {
            var visual = new GameObject(objectName);
            visual.transform.SetParent(artRoot, true);
            visual.transform.position = new Vector3(position.x, position.y, 0f);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.color = color ?? Color.white;
            SetWorldSize(visual.transform, sprite, worldSize);
            return renderer;
        }

        private static void HideRenderer(GameObject target)
        {
            var renderer = target.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        private static void SetWorldSize(Transform target, Sprite sprite, Vector2 worldSize)
        {
            if (sprite == null)
            {
                return;
            }

            var spriteSize = sprite.bounds.size;
            var parentScale = target.parent != null ? target.parent.lossyScale : Vector3.one;
            target.localScale = new Vector3(
                SafeScale(worldSize.x, spriteSize.x, parentScale.x),
                SafeScale(worldSize.y, spriteSize.y, parentScale.y),
                1f);
        }

        private static float SafeScale(float desiredWorldSize, float spriteWorldSize, float parentScale)
        {
            var denominator = Mathf.Max(0.0001f, Mathf.Abs(spriteWorldSize * parentScale));
            return desiredWorldSize / denominator;
        }

        private static Sprite LoadSprite(string resourcePath)
        {
            if (SpriteCache.TryGetValue(resourcePath, out var cached))
            {
                return cached;
            }

            var fullPath = $"KenneyPlatformer/{resourcePath}";
            var importedSprite = Resources.Load<Sprite>(fullPath);
            if (importedSprite != null)
            {
                SpriteCache[resourcePath] = importedSprite;
                return importedSprite;
            }

            var texture = Resources.Load<Texture2D>(fullPath);
            if (texture == null)
            {
                Debug.LogWarning($"Kenney asset not found: {resourcePath}");
                return null;
            }

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit);
            sprite.name = texture.name;
            SpriteCache[resourcePath] = sprite;
            return sprite;
        }

        private static Sprite LoadSpriteSlice(string resourcePath, float yMinNormalized, float heightNormalized)
        {
            var cacheKey = $"{resourcePath}#slice:{yMinNormalized:0.###}:{heightNormalized:0.###}";
            if (SpriteCache.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            var texture = Resources.Load<Texture2D>($"KenneyPlatformer/{resourcePath}");
            if (texture == null)
            {
                Debug.LogWarning($"Kenney asset not found: {resourcePath}");
                return null;
            }

            var yMin = Mathf.Clamp01(yMinNormalized);
            var height = Mathf.Clamp01(heightNormalized);
            var y = Mathf.Round(texture.height * yMin);
            var pixelHeight = Mathf.Max(1f, Mathf.Round(texture.height * height));
            if (y + pixelHeight > texture.height)
            {
                pixelHeight = texture.height - y;
            }

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, y, texture.width, pixelHeight),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit);
            sprite.name = $"{texture.name}_slice";
            SpriteCache[cacheKey] = sprite;
            return sprite;
        }

        private static Sprite LoadSkyGradientSprite()
        {
            const string cacheKey = "__generated_sky_gradient";
            if (SpriteCache.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            var texture = new Texture2D(4, 64, TextureFormat.RGBA32, false)
            {
                name = "Generated Sky Gradient",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var bottom = new Color(0.78f, 0.92f, 1f, 1f);
            var top = new Color(0.48f, 0.78f, 0.97f, 1f);
            for (var y = 0; y < texture.height; y++)
            {
                var t = y / (float)(texture.height - 1);
                var color = Color.Lerp(bottom, top, t);
                for (var x = 0; x < texture.width; x++)
                {
                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit);
            sprite.name = texture.name;
            SpriteCache[cacheKey] = sprite;
            return sprite;
        }
    }
}
