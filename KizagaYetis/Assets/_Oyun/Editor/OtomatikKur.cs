using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

// Geliştirme aracı (oyuna girmez). Proje klasöründe şu dosyalar varsa derlemeden sonra çalışır, yoksa hiçbir şey yapmaz:
//   Temp/SahneKurIstegi.txt -> Bolum1 sahnesini kurar, Logs/Goruntu/ altına ekran görüntüsü alır.
//   Temp/TestIstegi.txt     -> otomatik testleri çalıştırır, sonucu Logs/TestSonucu.txt dosyasına yazar.
// Editör açıkken sahne kurma, test ve build işlerini elle tıklamadan yaptırmak için var.
[InitializeOnLoad]
public static class OtomatikKur
{
    private const string KurIstegi = "Temp/SahneKurIstegi.txt";
    private const string TestIstegi = "Temp/TestIstegi.txt";
    private const string TestSonucu = "Logs/TestSonucu.txt";

    private static readonly TestRunnerApi testler;

    static OtomatikKur()
    {
        // Testler oyunu başlatınca betikler yeniden yüklenir; sonuç dinleyicisi her yüklemede yeniden bağlanır.
        testler = ScriptableObject.CreateInstance<TestRunnerApi>();
        testler.RegisterCallbacks(new SonucYazici());
        EditorApplication.update += Yokla;
    }

    private static double sonrakiYoklama;
    private static bool yenilendi;

    // Saniyede bir istek dosyası var mı diye bakar; Unity arkada dururken de çalışır.
    private static void Yokla()
    {
        if (EditorApplication.timeSinceStartup < sonrakiYoklama) return;
        sonrakiYoklama = EditorApplication.timeSinceStartup + 1.0;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        if (!File.Exists(KurIstegi) && !File.Exists(TestIstegi)) return;

        // Önce değişen betikler derlensin: yoksa eski kodla kurulur. Derleme olursa betikler yeniden yüklenir, buraya baştan gelinir.
        if (!yenilendi)
        {
            yenilendi = true;
            AssetDatabase.Refresh();
            sonrakiYoklama = EditorApplication.timeSinceStartup + 2.0;
            return;
        }
        yenilendi = false;
        Calis();
    }

    private static void Calis()
    {
        if (File.Exists(KurIstegi))
        {
            File.Delete(KurIstegi);
            Kur();
        }
        if (File.Exists(TestIstegi))
        {
            File.Delete(TestIstegi);
            if (File.Exists(TestSonucu)) File.Delete(TestSonucu);
            Debug.Log("OTOMATIK_TEST_BASLADI");
            testler.Execute(new ExecutionSettings(new Filter { testMode = TestMode.PlayMode }));
        }
    }

    private static void Kur()
    {
        try
        {
            SahneKurucu.Kur();
            // Oyunda Awake'in gizlediği parçaları görüntü için gizle, sonra geri aç.
            GameObject sonuc = GameObject.Find("SonucPaneli");
            GameObject perde = GameObject.Find("DuraklatmaPaneli");
            GameObject yakalandin = GameObject.Find("Yakalandin");
            sonuc.SetActive(false); perde.SetActive(false); yakalandin.SetActive(false);
            Goruntu("kurulum_1_oyun");
            perde.SetActive(true);
            Goruntu("kurulum_2_duraklatildi");
            perde.SetActive(false); sonuc.SetActive(true);
            Goruntu("kurulum_3_sonuc");
            perde.SetActive(true); yakalandin.SetActive(true);
            Debug.Log("OTOMATIK_KUR_BITTI");
        }
        catch (System.Exception hata)
        {
            Debug.LogError("OTOMATIK_KUR_HATA: " + hata);
        }
    }

    private static void Goruntu(string ad)
    {
        Camera kamera = Camera.main;
        var hedef = new RenderTexture(1080, 1080, 24);
        kamera.targetTexture = hedef;
        Canvas.ForceUpdateCanvases();
        kamera.Render();
        RenderTexture.active = hedef;
        var doku = new Texture2D(1080, 1080, TextureFormat.RGB24, false);
        doku.ReadPixels(new Rect(0, 0, 1080, 1080), 0, 0);
        RenderTexture.active = null;
        kamera.targetTexture = null;
        Directory.CreateDirectory("Logs/Goruntu");
        File.WriteAllBytes("Logs/Goruntu/" + ad + ".png", doku.EncodeToPNG());
        Object.DestroyImmediate(doku);
        hedef.Release();
        Object.DestroyImmediate(hedef);
    }

    private class SonucYazici : ICallbacks
    {
        private readonly StringBuilder satirlar = new StringBuilder();

        public void RunStarted(ITestAdaptor testsToRun) { }
        public void TestStarted(ITestAdaptor test) { }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.HasChildren) return;
            satirlar.AppendLine(result.TestStatus + " | " + result.Name + (string.IsNullOrEmpty(result.Message) ? "" : " | " + result.Message));
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText(TestSonucu,
                "gecen:" + result.PassCount + " kalan:" + result.FailCount + " atlanan:" + result.SkipCount + "\n" + satirlar);
            Debug.Log("OTOMATIK_TEST_BITTI gecen:" + result.PassCount + " kalan:" + result.FailCount);
        }
    }
}
