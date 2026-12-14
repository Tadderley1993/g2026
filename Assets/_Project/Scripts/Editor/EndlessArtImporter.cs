using UnityEditor;
using UnityEngine;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Import rules for the Endless street art (Assets/_Project/Art/Sprites/Endless/...):
    /// single sprite, bottom-centre pivot (so pieces stand on the street line), alpha as
    /// transparency, no mipmaps, clamped. Applied automatically on import; to re-apply to
    /// art already in the project, right-click the folder > Reimport.
    /// </summary>
    public sealed class EndlessArtImporter : AssetPostprocessor
    {
        public const string Folder = "Assets/_Project/Art/Sprites/Endless/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').StartsWith(Folder)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100f;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.Compressed;

            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            ti.SetTextureSettings(settings);
        }
    }
}
