using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypePlayerFactory
    {
        public static void Build(Transform root, PrototypeGameState gameState)
        {
            Build(root, gameState, PrototypeLevelSettings.PlayerSpawn);
        }

        public static void Build(Transform root, PrototypeGameState gameState, Vector2 spawnPoint)
        {
            var player = PrototypeRuntimeFactory.CreateBox("Player", spawnPoint, new Vector2(0.78f, 1.12f), new Color(0.93f, 0.23f, 0.18f), root, true, 10, PrototypeLayers.Player);
            player.tag = "Player";

            var rootRenderer = player.GetComponent<SpriteRenderer>();
            rootRenderer.enabled = false;
            var characterRenderer = CreateCharacterVisual(player.transform);

            var body = player.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sharedMaterial = PrototypeRuntimeFactory.CreatePhysicsMaterial();

            var controller = player.AddComponent<PrototypePlayerController>();
            controller.GroundMask = 1 << PrototypeLayers.Ground;
            controller.VisualRenderer = characterRenderer;

            var animation = player.AddComponent<PrototypePlayerAnimation>();
            animation.Controller = controller;
            animation.Renderer = characterRenderer;
            gameState.RegisterPlayer(controller);

            var cameraFollow = Camera.main != null ? Camera.main.GetComponent<SmoothCameraFollow>() : null;
            if (cameraFollow != null)
            {
                cameraFollow.Target = player.transform;
            }
        }

        private static SpriteRenderer CreateCharacterVisual(Transform player)
        {
            var visual = new GameObject("Character Visual");
            visual.transform.SetParent(player, false);
            visual.transform.localPosition = new Vector3(0f, -0.5f, 0f);

            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = PrototypeCharacterSpriteLibrary.Idle;
            renderer.sortingOrder = 10;

            if (renderer.sprite != null)
            {
                const float targetCanvasHeight = 1.7f;
                var uniformWorldScale = targetCanvasHeight / Mathf.Max(0.001f, renderer.sprite.bounds.size.y);
                var playerScale = player.lossyScale;
                visual.transform.localScale = new Vector3(
                    uniformWorldScale / Mathf.Max(0.001f, Mathf.Abs(playerScale.x)),
                    uniformWorldScale / Mathf.Max(0.001f, Mathf.Abs(playerScale.y)),
                    1f);
            }

            return renderer;
        }
    }
}
