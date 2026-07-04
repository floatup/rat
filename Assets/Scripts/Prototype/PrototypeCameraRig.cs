using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeCameraRig
    {
        public static void SetupMenuCamera()
        {
            var camera = GetOrCreateCamera();
            camera.transform.SetParent(null);
            camera.orthographic = true;
            camera.orthographicSize = 5.6f;
            camera.backgroundColor = new Color(0.10f, 0.15f, 0.23f);
            camera.transform.position = new Vector3(0f, 0f, -10f);

            var follow = camera.GetComponent<SmoothCameraFollow>();
            if (follow != null)
            {
                follow.Target = null;
            }
        }

        public static void SetupLevelCamera()
        {
            SetupLevelCamera(PrototypeLevelSettings.PlayerSpawn, new Vector2(-8.5f, -0.5f), new Vector2(32f, 3.2f));
        }

        public static void SetupLevelCamera(Vector2 spawnPoint, Vector2 minBounds, Vector2 maxBounds)
        {
            var camera = GetOrCreateCamera();
            camera.transform.SetParent(null);
            camera.orthographic = true;
            camera.orthographicSize = 5.6f;
            camera.backgroundColor = new Color(0.45f, 0.72f, 0.95f);
            camera.transform.position = new Vector3(spawnPoint.x + 3f, 0f, -10f);

            var follow = camera.gameObject.GetComponent<SmoothCameraFollow>();
            if (follow == null)
            {
                follow = camera.gameObject.AddComponent<SmoothCameraFollow>();
            }

            follow.MinX = minBounds.x;
            follow.MaxX = maxBounds.x;
            follow.MinY = minBounds.y;
            follow.MaxY = maxBounds.y;
        }

        private static Camera GetOrCreateCamera()
        {
            var camera = Camera.main;
            if (camera != null)
            {
                return camera;
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            return camera;
        }
    }

    public sealed class SmoothCameraFollow : MonoBehaviour
    {
        public Transform Target;
        public float MinX;
        public float MaxX;
        public float MinY;
        public float MaxY;

        [SerializeField] private float smoothTime = 0.12f;
        [SerializeField] private Vector2 offset = new(2.5f, 1.0f);

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (Target == null)
            {
                return;
            }

            var desired = new Vector3(Target.position.x + offset.x, Target.position.y + offset.y, -10f);
            desired.x = Mathf.Clamp(desired.x, MinX, MaxX);
            desired.y = Mathf.Clamp(desired.y, MinY, MaxY);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }
    }
}
