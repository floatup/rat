using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeGroundAuthoring : MonoBehaviour
    {
        public Color BodyColor = new(0.38f, 0.24f, 0.13f);
        public Color TopColor = new(0.21f, 0.67f, 0.24f);
        public bool ShowGrassTop = true;
        public bool UseUnitWidth = true;

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
#if UNITY_EDITOR
            if (UnityEditor.BuildPipeline.isBuildingPlayer)
            {
                return;
            }
#endif
            Configure();
        }

        public void RefreshPreview()
        {
            Configure();
        }

        private void Configure()
        {
            if (!ShowGrassTop)
            {
                DisableNonFloorBlock();
                return;
            }

            if (ShowGrassTop && PrototypeGroundSpriteLibrary.Ground != null && UseUnitWidth)
            {
                NormalizeTransform();
            }

            PrototypeAuthoringUtility.ApplyBox(gameObject, BodyColor, true, false, PrototypeLayers.Ground, 0);
            GetComponent<BoxCollider2D>().enabled = true;
            if (ShowGrassTop && PrototypeGroundSpriteLibrary.Ground != null)
            {
                ConfigureTexturedGround(PrototypeGroundSpriteLibrary.Ground);
                return;
            }

            var rootRenderer = GetComponent<SpriteRenderer>();
            rootRenderer.enabled = true;
            SetChildActive("Ground Texture", false);
            ConfigureGrassTop();
        }

        private void DisableNonFloorBlock()
        {
            var renderer = GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            SetChildActive("Ground Texture", false);
            SetChildActive("Grass Top", false);
        }

        private void NormalizeTransform()
        {
            var currentScale = transform.localScale;
            var requestedSize = new Vector2(Mathf.Abs(currentScale.x), Mathf.Abs(currentScale.y));
            var normalizedSize = PrototypeGroundLayout.NormalizeSize(requestedSize);
            var normalizedPosition = PrototypeGroundLayout.PreserveTopSurface(transform.localPosition, requestedSize, normalizedSize);

            transform.localPosition = new Vector3(normalizedPosition.x, normalizedPosition.y, transform.localPosition.z);
            transform.localScale = new Vector3(
                (currentScale.x < 0f ? -1f : 1f) * normalizedSize.x,
                (currentScale.y < 0f ? -1f : 1f) * normalizedSize.y,
                currentScale.z);
        }

        private void ConfigureTexturedGround(Sprite sprite)
        {
            GetComponent<SpriteRenderer>().enabled = false;
            SetChildActive("Grass Top", false);

            var visual = transform.Find("Ground Texture");
            if (visual == null)
            {
                visual = new GameObject("Ground Texture").transform;
                visual.SetParent(transform, false);
            }

            visual.gameObject.SetActive(true);
            visual.localPosition = Vector3.zero;
            visual.localRotation = Quaternion.identity;

            var worldScale = transform.lossyScale;
            var width = Mathf.Max(0.001f, Mathf.Abs(worldScale.x));
            var height = Mathf.Max(0.001f, Mathf.Abs(worldScale.y));
            visual.localScale = new Vector3(1f / width, 1f / height, 1f);

            var renderer = PrototypeAuthoringUtility.GetOrAdd<SpriteRenderer>(visual.gameObject);
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = new Vector2(width, height);
            renderer.sortingOrder = 0;
        }

        private void SetChildActive(string childName, bool active)
        {
            var child = transform.Find(childName);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
        }

        private void ConfigureGrassTop()
        {
            var top = transform.Find("Grass Top");
            if (!ShowGrassTop)
            {
                if (top != null)
                {
                    top.gameObject.SetActive(false);
                }

                return;
            }

            if (top == null)
            {
                top = new GameObject("Grass Top").transform;
                top.SetParent(transform, false);
            }

            top.gameObject.SetActive(true);
            top.localPosition = new Vector3(0f, 0.58f, 0f);
            top.localRotation = Quaternion.identity;
            top.localScale = new Vector3(1f, 0.16f, 1f);
            PrototypeAuthoringUtility.ApplyBox(top.gameObject, TopColor, false, false, 0, 1);
        }
    }
}
