using System;
using UnityEditor;

namespace DuAnMa.Editor
{
    // Defaults apply only on the first import, never on existing .meta files.
    // Keep this class under an Editor folder: it is not included in player builds.
    public sealed class ProjectAssetImportDefaults : AssetPostprocessor
    {
        private const string Root = "Assets/_Project/";

        private bool IsIn(string folder)
        {
            return assetPath.StartsWith(Root + folder + "/", StringComparison.Ordinal);
        }

        private void OnPreprocessModel()
        {
            if (!assetImporter.importSettingsMissing ||
                (!IsIn("Models") && !IsIn("Animations")))
                return;

            var importer = (ModelImporter)assetImporter;
            importer.importCameras = false;
            importer.importLights = false;
            importer.isReadable = false;
            // Keep scale, rig type, animation, blend shapes and material settings.
            // These depend on the model and must be checked by the artist.
        }

        private void OnPreprocessTexture()
        {
            if (!assetImporter.importSettingsMissing)
                return;

            var importer = (TextureImporter)assetImporter;
            bool icon = IsIn("UI/Icons");
            bool ui = icon || IsIn("Textures/UI");
            int maxSize;
            if (icon) maxSize = 256;
            else if (ui || IsIn("Textures/Props")) maxSize = 512;
            else if (IsIn("Textures/Characters")) maxSize = 1024;
            else if (IsIn("Textures/Environment")) maxSize = 2048;
            else return;

            // Special-purpose textures (HDR, lightmaps, etc.) are opt-in/manual.
            if (importer.textureType != TextureImporterType.Default &&
                importer.textureType != TextureImporterType.NormalMap &&
                importer.textureType != TextureImporterType.Sprite)
                return;

            if (ui && importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
            }

            importer.maxTextureSize = maxSize;
            importer.isReadable = false;
            importer.textureCompression = TextureImporterCompression.Compressed;
            // Do not force ASTC/ETC2 or overwrite platform-specific settings.
            // Unity chooses formats per build target; profile on target phones.
        }

        private void OnPreprocessAudio()
        {
            if (!assetImporter.importSettingsMissing)
                return;

            bool sfx = IsIn("Audio/SFX");
            bool longClip = IsIn("Audio/Music") || IsIn("Audio/Ambience");
            if (!sfx && !longClip) return;

            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.loadType = sfx
                ? UnityEngine.AudioClipLoadType.DecompressOnLoad
                : UnityEngine.AudioClipLoadType.Streaming;
            settings.compressionFormat = sfx
                ? UnityEngine.AudioCompressionFormat.ADPCM
                : UnityEngine.AudioCompressionFormat.Vorbis;
            if (longClip) settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
        }
    }
}
