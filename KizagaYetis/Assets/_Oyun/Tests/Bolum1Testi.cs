using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Bölüm 1'i sahte fareyle oynar: gerçek fare yerine Ilerle() doğrudan çağrılır.
public class Bolum1Testi
{
    private const float Kare = 0.02f;
    private BolumYoneticisi bolum;
    private NoelBaba noel;

    [UnitySetUp]
    public IEnumerator Hazirla()
    {
        Random.InitState(7);
        SceneManager.LoadScene("Bolum1");
        yield return null;
        bolum = Object.FindAnyObjectByType<BolumYoneticisi>();
        noel = Object.FindAnyObjectByType<NoelBaba>();
        bolum.enabled = false; // gerçek fareyi okumasın
    }

    private void DurumaKadar(NoelDurumu durum)
    {
        for (int i = 0; i < 2000 && noel.Durum != durum; i++) bolum.Ilerle(Kare, false, Vector2.zero);
        Assert.AreEqual(durum, noel.Durum);
    }

    [UnityTest]
    public IEnumerator DikkatliOyuncuKazanir()
    {
        Goruntu("1_baslangic");
        for (int no = 1; no <= 4; no++)
        {
            Transform tekerlek = GameObject.Find("Tekerlek" + no).transform;
            Tekerlek bilgi = tekerlek.GetComponent<Tekerlek>();
            Vector2 yuva = GameObject.Find("Yuva" + no).transform.position;
            Vector2 fare = tekerlek.position;
            bool basili = false;

            for (int i = 0; i < 4000 && !bilgi.SikildiMi; i++)
            {
                bool guvenli = noel.Durum == NoelDurumu.ArkasiDonuk;
                if (!guvenli) { basili = false; fare = tekerlek.position; }
                else if (bilgi.YuvadaMi && Vector2.Distance(fare, yuva) > 0.01f) { basili = false; fare = yuva; }
                else if (!basili) basili = true;
                else if (!bilgi.YuvadaMi) fare = Vector2.MoveTowards(fare, yuva, 5f * Kare);
                bolum.Ilerle(Kare, basili, fare);
                if (no == 2 && bilgi.YuvadaMi && i % 40 == 0) Goruntu("2_sikma");
            }
            Assert.IsTrue(bilgi.SikildiMi, "Tekerlek " + no + " sıkılmadı");
        }
        Assert.IsTrue(bolum.BolumBitti);
        Assert.IsTrue(bolum.Kazandi);
        Assert.AreEqual(2, bolum.KalanHak);
        Goruntu("5_kazandi");
        yield return null;
    }

    [UnityTest]
    public IEnumerator UcuncuYakalanmadaBiter()
    {
        for (int kez = 1; kez <= 3; kez++)
        {
            DurumaKadar(NoelDurumu.Bakiyor);
            bolum.Ilerle(Kare, true, Vector2.zero);
            bolum.Ilerle(Kare, true, Vector2.zero); // aynı bakışta ikinci kez sayılmamalı
            if (kez == 1) Goruntu("4_yakalandi");
            Assert.AreEqual(Mathf.Max(0, 2 - kez), bolum.KalanHak);
            Assert.AreEqual(kez == 3, bolum.BolumBitti);
            if (kez < 3) DurumaKadar(NoelDurumu.ArkasiDonuk);
        }
        Assert.IsFalse(bolum.Kazandi);
        yield return null;
    }

    [UnityTest]
    public IEnumerator BakistanOnceUyariGelirVeBirakanYakalanmaz()
    {
        DurumaKadar(NoelDurumu.Uyariyor);
        Goruntu("3_uyari");
        bolum.Ilerle(Kare, true, Vector2.zero);
        Assert.AreEqual(2, bolum.KalanHak);
        DurumaKadar(NoelDurumu.Bakiyor);
        DurumaKadar(NoelDurumu.ArkasiDonuk);
        Assert.AreEqual(2, bolum.KalanHak);
        yield return null;
    }

    [UnityTest]
    public IEnumerator SureBitinceKaybedilirVeYenidenBaslar()
    {
        for (int i = 0; i < 6100 && !bolum.BolumBitti; i++) bolum.Ilerle(Kare, false, Vector2.zero);
        Assert.IsTrue(bolum.BolumBitti);
        Assert.IsFalse(bolum.Kazandi);
        GameObject.Find("YenidenDugmesi").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        yield return null;
        yield return null;
        bolum = Object.FindAnyObjectByType<BolumYoneticisi>();
        Assert.IsFalse(bolum.BolumBitti);
        Assert.Greater(bolum.KalanSure, 115f);
    }

    private static void Goruntu(string ad)
    {
        Camera kamera = Camera.main;
        var hedef = new RenderTexture(900, 900, 24);
        kamera.targetTexture = hedef;
        Canvas.ForceUpdateCanvases();
        kamera.Render();
        RenderTexture.active = hedef;
        var doku = new Texture2D(900, 900, TextureFormat.RGB24, false);
        doku.ReadPixels(new Rect(0, 0, 900, 900), 0, 0);
        RenderTexture.active = null;
        kamera.targetTexture = null;
        Directory.CreateDirectory("Logs/Goruntu");
        File.WriteAllBytes("Logs/Goruntu/" + ad + ".png", doku.EncodeToPNG());
    }
}
