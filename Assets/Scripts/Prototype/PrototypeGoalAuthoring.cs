using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeGoalAuthoring : MonoBehaviour
    {
        public Color DoorColor = new(0.48f, 0.24f, 0.10f);

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
            Configure();
        }

        private void OnTransformParentChanged()
        {
            Configure();
        }

        private void Configure()
        {
            PrototypeAuthoringUtility.ApplyBox(gameObject, DoorColor, true, true, PrototypeLayers.Goal, 3);
            PrototypeAuthoringUtility.GetOrAdd<DoorTrigger>(gameObject);
            ConfigureDoorPreview();
            ConfigureGemSlotPreview();
        }

        private void ConfigureDoorPreview()
        {
            var sprite = PrototypeDoorSpriteLibrary.Door;
            if (sprite == null)
            {
                return;
            }

            GetComponent<SpriteRenderer>().enabled = false;
            var visual = ConfigurePreviewLayer("Door Visual Preview", sprite, 1f, 3, Color.white);
            ConfigurePreviewLayer("Door Glow Preview", sprite, 1.08f, 2, new Color(0.48f, 0.24f, 1f, 0.22f));
            visual.SetAsLastSibling();
        }

        private Transform ConfigurePreviewLayer(string name, Sprite sprite, float scaleMultiplier, int sortingOrder, Color color)
        {
            var preview = transform.Find(name);
            if (preview == null)
            {
                preview = new GameObject(name).transform;
                preview.SetParent(transform, false);
            }

            preview.localPosition = Vector3.zero;
            preview.localRotation = Quaternion.identity;

            var bounds = sprite.bounds.size;
            var worldScale = transform.lossyScale;
            var desiredSpriteScale = Mathf.Abs(worldScale.y) / Mathf.Max(0.001f, bounds.y) * scaleMultiplier;
            preview.localScale = new Vector3(
                desiredSpriteScale / Mathf.Max(0.001f, Mathf.Abs(worldScale.x)),
                desiredSpriteScale / Mathf.Max(0.001f, Mathf.Abs(worldScale.y)),
                1f);

            var renderer = PrototypeAuthoringUtility.GetOrAdd<SpriteRenderer>(preview.gameObject);
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.color = color;
            return preview;
        }

        private void ConfigureGemSlotPreview()
        {
            var level = GetComponentInParent<PrototypeLevelAuthoring>()?.LevelNumber ?? 1;
            var sprite = PrototypeLevelGemLibrary.GetSprite(level);
            if (sprite == null)
            {
                return;
            }

            var slot = transform.Find("Gem Slot Preview");
            if (slot == null)
            {
                slot = new GameObject("Gem Slot Preview").transform;
                slot.SetParent(transform, false);
            }

            slot.localPosition = new Vector3(0f, -0.035f, 0f);
            slot.localRotation = Quaternion.identity;

            var bounds = sprite.bounds.size;
            var worldScale = transform.lossyScale;
            slot.localScale = new Vector3(
                0.72f / Mathf.Max(0.001f, bounds.x * Mathf.Abs(worldScale.x)),
                0.72f / Mathf.Max(0.001f, bounds.y * Mathf.Abs(worldScale.y)),
                1f);

            var renderer = PrototypeAuthoringUtility.GetOrAdd<SpriteRenderer>(slot.gameObject);
            renderer.sprite = sprite;
            renderer.sortingOrder = 4;
            renderer.color = new Color(0.025f, 0.025f, 0.035f, 0.88f);
        }
    }
}
