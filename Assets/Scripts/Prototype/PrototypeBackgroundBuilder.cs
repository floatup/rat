using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeBackgroundBuilder
    {
        private const float ExtraHorizontalPadding = 1.5f;
        private const float ExtraVerticalPadding = 1f;

        private static Sprite backgroundSprite;

        public static void Build(Transform root, int level)
        {
            var sprite = backgroundSprite != null
                ? backgroundSprite
                : backgroundSprite = Resources.Load<Sprite>("Backgrounds/LevelBackground");

            if (sprite == null)
            {
                BuildFallback(root, level);
                return;
            }

            CalculateCoverage(root, out var minimumX, out var maximumX, out var minimumY, out var maximumY);
            var height = maximumY - minimumY;
            var centerY = (minimumY + maximumY) * 0.5f;
            var spriteSize = sprite.bounds.size;
            var scale = height / Mathf.Max(0.001f, spriteSize.y);
            var tileWidth = spriteSize.x * scale;
            var requiredWidth = maximumX - minimumX;
            var tileCount = Mathf.Max(1, Mathf.CeilToInt(requiredWidth / tileWidth) + 2);
            var totalWidth = tileCount * tileWidth;
            var firstCenterX = (minimumX + maximumX - totalWidth) * 0.5f + tileWidth * 0.5f;

            var backgroundRoot = new GameObject("Adaptive Background");
            backgroundRoot.transform.SetParent(root, false);

            for (var i = 0; i < tileCount; i++)
            {
                var tile = new GameObject($"Background Tile {i + 1}");
                tile.transform.SetParent(backgroundRoot.transform, false);
                tile.transform.position = new Vector3(firstCenterX + i * tileWidth, centerY, 5f);
                tile.transform.localScale = Vector3.one * scale;

                var renderer = tile.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = -20;
            }

            var coverageCenter = new Vector2((minimumX + maximumX) * 0.5f, centerY);
            var coverageSize = new Vector2(maximumX - minimumX, height);
            PrototypeRuntimeFactory.CreateBox(
                "Distance Haze",
                coverageCenter,
                coverageSize,
                new Color(0.86f, 0.94f, 0.96f, 0.28f),
                backgroundRoot.transform,
                false,
                -19);
        }

        private static void CalculateCoverage(Transform root, out float minimumX, out float maximumX, out float minimumY, out float maximumY)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var hasBounds = false;
            var bounds = new Bounds(Vector3.zero, Vector3.zero);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i].enabled)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            minimumX = hasBounds ? bounds.min.x : -12f;
            maximumX = hasBounds ? bounds.max.x : 36f;
            minimumY = hasBounds ? bounds.min.y : -4f;
            maximumY = hasBounds ? bounds.max.y : 5f;

            var camera = Camera.main;
            var halfHeight = camera != null && camera.orthographic ? camera.orthographicSize : 5.6f;
            var aspect = camera != null && camera.aspect > 0f ? camera.aspect : 16f / 9f;
            var halfWidth = halfHeight * aspect;
            var follow = camera != null ? camera.GetComponent<SmoothCameraFollow>() : null;
            if (follow != null)
            {
                minimumX = Mathf.Min(minimumX, follow.MinX - halfWidth);
                maximumX = Mathf.Max(maximumX, follow.MaxX + halfWidth);
                minimumY = Mathf.Min(minimumY, follow.MinY - halfHeight);
                maximumY = Mathf.Max(maximumY, follow.MaxY + halfHeight);
            }
            else
            {
                minimumX -= halfWidth;
                maximumX += halfWidth;
                minimumY -= halfHeight;
                maximumY += halfHeight;
            }

            minimumX -= ExtraHorizontalPadding;
            maximumX += ExtraHorizontalPadding;
            minimumY -= ExtraVerticalPadding;
            maximumY += ExtraVerticalPadding;
        }

        private static void BuildFallback(Transform root, int level)
        {
            var sky = level == 1
                ? new Color(0.52f, 0.78f, 0.98f)
                : Color.Lerp(new Color(0.52f, 0.78f, 0.98f), new Color(0.72f, 0.58f, 0.98f), (level - 1) * 0.16f);
            PrototypeRuntimeFactory.CreateBox("Sky", new Vector2(12f, 0f), new Vector2(64f, 18f), sky, root, false, -20);
        }
    }
}
