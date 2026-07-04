#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace RatGame.Editor
{
    public sealed class PrototypeGemTextureSetup : AssetPostprocessor
    {
        private const string GemFolder = "Assets/Resources/Keys";
        private const string PortalFolder = "Assets/Resources/Portals";
        private const string GroundFolder = "Assets/Resources/Terrain";
        private const string HazardFolder = "Assets/Resources/Hazards";
        private const string TimeBallFolder = "Assets/Resources/TimeBalls";
        private const string BackgroundFolder = "Assets/Resources/Backgrounds";

        [InitializeOnLoadMethod]
        private static void ScheduleExistingTextureSetup()
        {
            EditorApplication.delayCall += ConfigureExistingTextures;
        }

        private void OnPreprocessTexture()
        {
            if (!IsManagedSpritePath(assetPath))
            {
                return;
            }

            ApplySettings((TextureImporter)assetImporter, IsGroundPath(assetPath), IsBackgroundPath(assetPath));
        }

        private static void ConfigureExistingTextures()
        {
            ConfigureFolder(GemFolder, false);
            ConfigureFolder(PortalFolder, false);
            ConfigureFolder(GroundFolder, true);
            ConfigureFolder(HazardFolder, false);
            ConfigureFolder(TimeBallFolder, false);
            ConfigureFolder(BackgroundFolder, false, true);
        }

        private static void ConfigureFolder(string folder, bool isGround, bool isBackground = false)
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (AssetImporter.GetAtPath(path) is TextureImporter importer && ApplySettings(importer, isGround, isBackground))
                {
                    importer.SaveAndReimport();
                }
            }
        }

        private static bool ApplySettings(TextureImporter importer, bool isGround, bool isBackground)
        {
            var changed = false;
            changed |= SetIfDifferent(importer.textureType, TextureImporterType.Sprite, value => importer.textureType = value);
            changed |= SetIfDifferent(importer.spriteImportMode, SpriteImportMode.Single, value => importer.spriteImportMode = value);
            changed |= SetIfDifferent(importer.alphaIsTransparency, true, value => importer.alphaIsTransparency = value);
            changed |= SetIfDifferent(importer.mipmapEnabled, false, value => importer.mipmapEnabled = value);
            changed |= SetIfDifferent(importer.filterMode, FilterMode.Bilinear, value => importer.filterMode = value);
            changed |= SetIfDifferent(importer.wrapMode, isGround ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, value => importer.wrapMode = value);
            changed |= SetIfDifferent(importer.textureCompression, TextureImporterCompression.Uncompressed, value => importer.textureCompression = value);
            changed |= SetIfDifferent(importer.maxTextureSize, isGround || isBackground ? 2048 : 512, value => importer.maxTextureSize = value);
            changed |= SetIfDifferent(importer.spritePixelsPerUnit, isGround ? 400f : 100f, value => importer.spritePixelsPerUnit = value);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteMeshType != SpriteMeshType.FullRect)
            {
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                changed = true;
            }

            return changed;
        }

        private static bool IsManagedSpritePath(string path)
        {
            return path.StartsWith(GemFolder, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(PortalFolder, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(GroundFolder, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(HazardFolder, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(TimeBallFolder, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(BackgroundFolder, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsGroundPath(string path)
        {
            return path.StartsWith(GroundFolder, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsBackgroundPath(string path)
        {
            return path.StartsWith(BackgroundFolder, StringComparison.OrdinalIgnoreCase);
        }

        private static bool SetIfDifferent<T>(T current, T desired, Action<T> setter)
        {
            if (Equals(current, desired))
            {
                return false;
            }

            setter(desired);
            return true;
        }
    }
}
#endif
