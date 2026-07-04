using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypePortalEntranceAuthoring : MonoBehaviour
    {
        [Min(1)] public int PortalId = 1;

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
            Configure();
        }

        private void Configure()
        {
            PrototypeAuthoringUtility.ApplyBox(gameObject, new Color(0.10f, 0.78f, 1f, 0.78f), true, true, 0, 6);
            ApplySprite(PrototypePortalSpriteLibrary.Entrance);
        }

        private void ApplySprite(Sprite sprite)
        {
            if (sprite == null)
            {
                return;
            }

            var renderer = GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = Vector2.one;
        }
    }
}
