using UnityEditor;
using UnityEngine;

// Audio klasörüne giren sesleri ilk içe aktarımda ayarlar: müzik sıkıştırılmış kalır (az yer), kısa sesler hazır açılır (gecikmesiz çalar).
// Sadece editörde çalışır. Sonradan elle değiştirilen ayarlara dokunmaz.
public class SesIceAktarma : AssetPostprocessor
{
    private const string Klasor = "Assets/_Oyun/Audio/";

    private void OnPreprocessAudio()
    {
        if (!assetImporter.importSettingsMissing || !assetPath.StartsWith(Klasor)) return;
        var ayar = (AudioImporter)assetImporter;
        bool muzik = assetPath.StartsWith(Klasor + "Muzik");
        AudioImporterSampleSettings ornekleme = ayar.defaultSampleSettings;
        ornekleme.loadType = muzik ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        ornekleme.compressionFormat = muzik ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
        ornekleme.quality = 0.6f;
        ornekleme.preloadAudioData = true;
        ayar.defaultSampleSettings = ornekleme;
    }
}
