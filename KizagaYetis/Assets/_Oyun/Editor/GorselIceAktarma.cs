using UnityEditor;

// Çizim klasörlerine (Sahne, Karakter, Arayuz, Gorev, Menu, Logo) giren PNG'leri ilk içe aktarımda oyunun ölçüsüne göre ayarlar.
// 200 piksel = 1 birim: Illustrator'daki 1000 birimlik sayfa, kameranın gördüğü 10,8 birime denk gelir.
// Sadece editörde çalışır. Sonradan elle değiştirilen ayarlara dokunmaz.
public class GorselIceAktarma : AssetPostprocessor
{
    public const float BirimBasinaPiksel = 200f;

    private static readonly string[] Klasorler =
    {
        "Assets/_Oyun/Sprites/Sahne/",
        "Assets/_Oyun/Sprites/Karakter/",
        "Assets/_Oyun/Sprites/Arayuz/",
        "Assets/_Oyun/Sprites/Gorev/",
        "Assets/_Oyun/Sprites/Menu/",
        "Assets/_Oyun/Sprites/Logo/",
    };

    private void OnPreprocessTexture()
    {
        if (!assetImporter.importSettingsMissing) return; // daha önce ayarlanmış
        if (!BizimKlasorde(assetPath)) return;

        var ayar = (TextureImporter)assetImporter;
        ayar.textureType = TextureImporterType.Sprite;
        ayar.spriteImportMode = SpriteImportMode.Single;
        ayar.spritePixelsPerUnit = BirimBasinaPiksel;
        ayar.mipmapEnabled = false;
        ayar.alphaIsTransparency = true;
        ayar.maxTextureSize = 4096; // arka plan 2160 piksel; varsayılan 2048 onu küçültürdü
        ayar.textureCompression = TextureImporterCompression.Uncompressed; // düz renkli çizimde sıkıştırma lekesi olmasın
    }

    private static bool BizimKlasorde(string yol)
    {
        foreach (string klasor in Klasorler)
            if (yol.StartsWith(klasor)) return true;
        return false;
    }
}
