using System.Collections.Generic;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeRuntimeFactory
    {
        public static GameObject CreatePlatform(string name, Vector2 position, Vector2 size, Color bodyColor, Color topColor, Transform parent)
        {
            var groundSprite = PrototypeGroundSpriteLibrary.Ground;
            if (groundSprite != null)
            {
                var normalizedSize = PrototypeGroundLayout.NormalizeSize(size);
                var normalizedPosition = PrototypeGroundLayout.PreserveTopSurface(position, size, normalizedSize);
                var texturedPlatform = new GameObject(name);
                texturedPlatform.transform.SetParent(parent, true);
                texturedPlatform.transform.position = normalizedPosition;
                texturedPlatform.layer = PrototypeLayers.Ground;

                var renderer = texturedPlatform.AddComponent<SpriteRenderer>();
                renderer.sprite = groundSprite;
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.tileMode = SpriteTileMode.Continuous;
                renderer.size = normalizedSize;
                renderer.sortingOrder = 0;

                var collider = texturedPlatform.AddComponent<BoxCollider2D>();
                collider.size = normalizedSize;
                return texturedPlatform;
            }

            var platform = CreateBox(name, position, size, bodyColor, parent, true, 0, PrototypeLayers.Ground);
            CreateBox(name + " Grass", position + Vector2.up * (size.y * 0.5f + 0.08f), new Vector2(size.x, 0.16f), topColor, parent, false, 1);
            return platform;
        }

        public static GameObject CreateCompactPlatform(string name, Vector2 position, Vector2 size, Color bodyColor, Color topColor, Transform parent)
        {
            var compactSize = new Vector2(Mathf.Max(0.25f, Mathf.Abs(size.x)), PrototypeGroundLayout.Thickness);
            var compactPosition = PrototypeGroundLayout.PreserveTopSurface(position, size, compactSize);
            var groundSprite = PrototypeGroundSpriteLibrary.Ground;
            if (groundSprite == null)
            {
                return CreateBox(name, compactPosition, compactSize, bodyColor, parent, true, 0, PrototypeLayers.Ground);
            }

            var platform = new GameObject(name);
            platform.transform.SetParent(parent, true);
            platform.transform.position = compactPosition;
            platform.layer = PrototypeLayers.Ground;

            var renderer = platform.AddComponent<SpriteRenderer>();
            renderer.sprite = groundSprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = compactSize;
            renderer.sortingOrder = 0;

            var collider = platform.AddComponent<BoxCollider2D>();
            collider.size = compactSize;
            return platform;
        }

        public static GameObject CreateBox(string name, Vector2 position, Vector2 size, Color color, Transform parent, bool collider, int sortingOrder, int layer = 0)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, true);
            gameObject.transform.position = new Vector3(position.x, position.y, 0f);
            gameObject.transform.localScale = new Vector3(size.x, size.y, 1f);
            gameObject.layer = layer;

            var renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = PrototypeSprites.Square(color);
            renderer.sortingOrder = sortingOrder;

            if (collider)
            {
                gameObject.AddComponent<BoxCollider2D>();
            }

            return gameObject;
        }

        public static PhysicsMaterial2D CreatePhysicsMaterial()
        {
            return new PhysicsMaterial2D("Prototype Player Material")
            {
                friction = 0f,
                bounciness = 0f
            };
        }
    }

    internal static class PrototypeSprites
    {
        private static readonly Dictionary<Color32, Sprite> Squares = new();
        private static readonly Dictionary<Color32, Sprite> Triangles = new();

        public static Sprite Square(Color color)
        {
            var key = (Color32)color;
            if (Squares.TryGetValue(key, out var sprite))
            {
                return sprite;
            }

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();

            sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            Squares.Add(key, sprite);
            return sprite;
        }

        public static Sprite Triangle(Color color)
        {
            var key = (Color32)color;
            if (Triangles.TryGetValue(key, out var sprite))
            {
                return sprite;
            }

            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };

            var clear = new Color(0f, 0f, 0f, 0f);
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var centeredX = Mathf.Abs(x - size * 0.5f);
                    var maxX = Mathf.Lerp(size * 0.5f, 0f, y / (float)(size - 1));
                    texture.SetPixel(x, y, centeredX <= maxX ? color : clear);
                }
            }

            texture.Apply();
            sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
            Triangles.Add(key, sprite);
            return sprite;
        }
    }
}
