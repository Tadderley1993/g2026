using UnityEditor;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Import rules for far background art (Assets/_Project/Art/Sprites/BrooklynFar/...): 128 pixels
    /// per metre, bottom-centre pivot, ASTC 4x4 with mipmaps so thin outlines stay clean. Skies are
    /// left uncompressed because compression puts visible bands in a gradient. Applied automatically.
    /// </summary>
    public sealed class FarBackgroundImporter : AssetPostprocessor
    {
        public const string Folder = "Assets/_Project/Art/Sprites/BrooklynFar/";
        public const float PixelsPerUnit = 128f;

        // Bump when these rules change so Unity reimports the art by itself.
        public override uint GetVersion() => 1;

        private void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            if (!path.StartsWith(Folder)) return;
            bool sky = path.StartsWith(Folder + "Sky/");

            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = PixelsPerUnit;
            ti.alphaIsTransparency = false; // the art already carries its colour past the edges
            ti.mipmapEnabled = !sky;
            ti.mipmapFilter = TextureImporterMipFilter.KaiserFilter;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = 4096;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.textureCompression = sky ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;

            // WebGL too: the phone test runs in Safari, which reads ASTC directly.
            foreach (string platform in new[] { "iPhone", "Android", "WebGL" })
            {
                TextureImporterPlatformSettings p = ti.GetPlatformTextureSettings(platform);
                p.overridden = true;
                p.maxTextureSize = 4096;
                p.format = sky ? TextureImporterFormat.RGBA32 : TextureImporterFormat.ASTC_4x4;
                ti.SetPlatformTextureSettings(p);
            }

            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spriteMeshType = SpriteMeshType.FullRect; // the day fade needs matching corners
            settings.spriteGenerateFallbackPhysicsShape = false;
            ti.SetTextureSettings(settings);
        }
    }
}
