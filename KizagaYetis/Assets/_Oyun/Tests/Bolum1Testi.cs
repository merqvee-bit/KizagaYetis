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
        int no = 1;
        for (; GameObject.Find("Tekerlek" + no) != null; no++)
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
            Assert.AreEqual(no * 100, bolum.Skor, "Her tekerlek 100 puan olmalı");
        }
        Assert.Greater(no, 1, "Sahnede tekerlek yok");
        Assert.IsTrue(bolum.BolumBitti);
        Assert.IsTrue(bolum.Kazandi);
        Assert.AreEqual(2, bolum.KalanHak);
        Assert.IsTrue(GameObject.Find("GorevYuvasi1").transform.Find("Tik").gameObject.activeSelf, "Biten görevin yuvasında tik olmalı");
        Goruntu("5_kazandi");
        yield return null;
    }

    [UnityTest]
    public IEnumerator SeritYuvasinaBasincaGorevDegisir()
    {
        GameObject tekerlekGorevi = Object.FindAnyObjectByType<TekerlekGorevi>().gameObject;
        Assert.IsFalse(GameObject.Find("GorevYuvasi1").transform.Find("Tik").gameObject.activeSelf, "Başta tik olmamalı");

        Tikla("GorevYuvasi2"); // oyunu henüz yazılmamış yuva
        Assert.AreEqual(1, bolum.SeciliGorev);
        Assert.IsFalse(tekerlekGorevi.activeSelf, "Başka yuva seçilince tekerlek oyunu gizlenmeli");
        Assert.IsNotNull(GameObject.Find("Yakinda"));
        for (int i = 0; i < 50; i++) bolum.Ilerle(Kare, true, Vector2.zero); // boş yuvada tıklamak sorun çıkarmamalı
        Assert.IsFalse(bolum.BolumBitti);
        Goruntu("7_baska_gorev");

        Tikla("GorevYuvasi1");
        Assert.AreEqual(0, bolum.SeciliGorev);
        Assert.IsTrue(tekerlekGorevi.activeSelf);
        Assert.IsNull(GameObject.Find("Yakinda"));
        yield return null;
    }

    [UnityTest]
    public IEnumerator NoelBabaYuruyerekGelirVeGider()
    {
        Transform gorunus = noel.transform.Find("Gorunus");
        Assert.IsFalse(gorunus.gameObject.activeSelf, "Başta dışarıda olmalı");

        DurumaKadar(NoelDurumu.Uyariyor);
        Assert.IsTrue(gorunus.gameObject.activeSelf);
        Assert.Greater(gorunus.localPosition.x, 3f, "Uyarı başında daha yolun başında olmalı");
        for (int i = 0; i < 25; i++) bolum.Ilerle(Kare, false, Vector2.zero);
        Goruntu("8_geliyor");

        DurumaKadar(NoelDurumu.Bakiyor);
        Assert.AreEqual(0f, gorunus.localPosition.x, 0.01f, "Bakarken yerinde durmalı");
        Goruntu("9_bakiyor");

        DurumaKadar(NoelDurumu.ArkasiDonuk);
        for (int i = 0; i < 25; i++) bolum.Ilerle(Kare, false, Vector2.zero);
        Assert.IsTrue(gorunus.gameObject.activeSelf);
        Assert.Greater(gorunus.localPosition.x, 0f, "Bakması bitince sağa yürümeli");
        for (int i = 0; i < 75; i++) bolum.Ilerle(Kare, false, Vector2.zero);
        Assert.IsFalse(gorunus.gameObject.activeSelf, "Çıkınca görünmemeli");
        yield return null;
    }

    private static void Tikla(string ad)
    {
        GameObject.Find(ad).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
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

    [UnityTest]
    public IEnumerator DurdurmaDugmesiSureyiDurdururVeDevamEttirir()
    {
        var dugme = GameObject.Find("DugmeDurdur").GetComponent<UnityEngine.UI.Button>();
        bolum.Ilerle(1f, false, Vector2.zero);
        float sure = bolum.KalanSure;

        dugme.onClick.Invoke();
        Assert.IsTrue(bolum.Duraklatildi);
        Goruntu("6_duraklatildi");
        for (int i = 0; i < 100; i++) bolum.Ilerle(Kare, true, Vector2.zero);
        Assert.AreEqual(sure, bolum.KalanSure, "Duraklatılmışken süre akmamalı");
        Assert.AreEqual(2, bolum.KalanHak, "Duraklatılmışken yakalanılmamalı");

        dugme.onClick.Invoke();
        Assert.IsFalse(bolum.Duraklatildi);
        bolum.Ilerle(1f, false, Vector2.zero);
        Assert.Less(bolum.KalanSure, sure);
        yield return null;
    }

    [UnityTest]
    public IEnumerator SesDugmesiSesiKapatirVeAcar()
    {
        var ses = Object.FindAnyObjectByType<SesDugmesi>();
        var dugme = ses.GetComponent<UnityEngine.UI.Button>();
        bool bastaAcik = ses.SesAcik;

        dugme.onClick.Invoke();
        Assert.AreEqual(!bastaAcik, ses.SesAcik);
        Assert.AreEqual(ses.SesAcik ? 1f : 0f, AudioListener.volume);

        dugme.onClick.Invoke(); // eski hâline döndür ki kayıtlı tercih bozulmasın
        Assert.AreEqual(bastaAcik, ses.SesAcik);
        Assert.AreEqual(bastaAcik ? 1f : 0f, AudioListener.volume);
        yield return null;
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
