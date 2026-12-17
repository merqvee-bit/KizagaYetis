using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// WebGL ve Windows build'ini alır. Çıktı proje klasörünün yanında: Builds/01_Build_Web ve Builds/02_Build_Windows (git'e girmez).
// İki menü komutu da Build Settings'teki sahne listesini kullanır; listeyi SahneKurucu yazar.
public static class OyunBuild
{
    private const string Klasor = "../Builds/";
    public const string Sonuc = "Logs/BuildSonucu.txt";

    [MenuItem("Kizaga Yetis/Build al/WebGL")]
    public static void Web()
    {
        // Sıkıştırılmış dosyaları sunucu ayarı istemeden açar: Netlify'da ve yerel sunucuda aynı klasör çalışır.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        // Tarayıcıda logo ve oyunun adı zaten HTML yükleme ekranında (WebGLTemplates); aynı resim bir daha çıkmasın.
        bool acilis = PlayerSettings.SplashScreen.show;
        PlayerSettings.SplashScreen.show = false;
        Al(BuildTarget.WebGL, BuildTargetGroup.WebGL, "01_Build_Web");
        PlayerSettings.SplashScreen.show = acilis;
    }

    [MenuItem("Kizaga Yetis/Build al/Windows")]
    public static void Windows() =>
        Al(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "02_Build_Windows", "/KizagaYetis.exe");

    private static void Al(BuildTarget hedef, BuildTargetGroup grup, string klasor, string dosya = "")
    {
        string yol = Klasor + klasor;
        if (Directory.Exists(yol)) Directory.Delete(yol, true); // eski build'den dosya kalmasın
        Directory.CreateDirectory(yol);
        BuildReport rapor = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, sahne => sahne.path),
            locationPathName = yol + dosya,
            target = hedef,
            targetGroup = grup,
        });

        BuildSummary ozet = rapor.summary;
        string satir = $"{klasor} {ozet.result} hata:{ozet.totalErrors} boyut:{ozet.totalSize / 1048576f:0.0} MB sure:{ozet.totalTime.TotalMinutes:0.0} dk";
        Directory.CreateDirectory("Logs");
        File.AppendAllText(Sonuc, satir + "\n");
        Debug.Log("BUILD_BITTI " + satir);
    }
}
