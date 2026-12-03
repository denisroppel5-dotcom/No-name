using UnityEditor;
using UnityEngine;

namespace NoName.EditorTools
{
    /// Stellt die Grafiken in Resources/Art automatisch richtig ein (Sprite, keine Mipmaps, Ränder für 9-Teilung).
    public class ArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Resources/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.spritePixelsPerUnit = 100;
            var name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(settings);
            ti.wrapMode = name.StartsWith("tile_") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.spriteBorder = name switch
            {
                _ when name.StartsWith("panelInset") => new Vector4(14, 14, 14, 14),
                _ when name.StartsWith("panel") => new Vector4(18, 18, 18, 18),
                _ when name.StartsWith("buttonLong") => new Vector4(14, 18, 14, 14),
                _ when name.StartsWith("buttonSquare") => new Vector4(12, 16, 12, 12),
                _ => Vector4.zero,
            };
        }
    }
}
