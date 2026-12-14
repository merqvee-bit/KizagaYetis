#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Dokuz oyunun her biri: kuralı doğru mu, bitiyor mu, Noel Baba bakınca PLAN.md'deki gibi mi davranıyor.
public class OyunTestleri : TestTemeli
{
    private IEnumerator Baslat(string sahne)
    {
        yield return SahneAc(sahne);
        NoelGelmesin();
    }

    // Oyunu bitirir; pencerenin 1 sn sonra kapandığını ve yuvanın tiklendiğini kontrol eder.
    private void BitirVeKontrolEt(Gorev gorev)
    {
        OynaBitir(gorev, () => Goruntu("oyun_" + gorev.name));
        Assert.AreSame(gorev, bolum.AcikGorev, "Pencere tik görünsün diye biraz açık kalmalı");
        Bekle(1.2f);
        Assert.IsNull(bolum.AcikGorev, "Pencere kendi kapanmalı");
        Transform yuva = GameObject.Find("GorevYuvasi" + (gorev.transform.GetSiblingIndex() + 1)).transform;
        Assert.IsTrue(yuva.Find("Tik").gameObject.activeSelf, "Biten oyunun yuvası tiklenmeli");
        Assert.AreEqual(0, bolum.Yakalanma);
    }

    [UnityTest]
    public IEnumerator Boyama()
    {
        yield return Baslat(Bolum1);
        var gorev = (BoyamaGorevi)Ac("Boyama");
        Surukle(new Vector2(-150f, 0f), new Vector2(150f, 0f));
        float oran = gorev.BoyananOran;
        Assert.Greater(oran, 0.05f);
        BakipGitsin();
        Assert.AreEqual(oran, gorev.BoyananOran, "Boya kalmalı");
        Surukle(new Vector2(-400f, 200f), new Vector2(-300f, 200f));
        Assert.AreEqual(oran, gorev.BoyananOran, "Roketin dışı boyanmaz");
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator Dikme()
    {
        yield return Baslat(Bolum1);
        Gorev gorev = Ac("Dikme");
        Surukle(Yeri(gorev, "Nokta2"), Yeri(gorev, "Nokta3"));
        Assert.AreEqual(0f, gorev.Ilerleme, "Sırası gelmeyen noktadan başlanmaz");
        TikVer(Yeri(gorev, "Nokta1"));
        TikVer(Yeri(gorev, "Nokta2"));
        Assert.AreEqual(0f, gorev.Ilerleme, "Tıklamak yetmez, sürüklemek gerekir");
        Surukle(Yeri(gorev, "Nokta1"), Yeri(gorev, "Nokta2"));
        Surukle(Yeri(gorev, "Nokta2"), Yeri(gorev, "Nokta3"));
        float ilerleme = gorev.Ilerleme;
        Assert.AreEqual(2f / 6f, ilerleme, 0.001f);
        BakipGitsin();
        Assert.AreEqual(ilerleme, gorev.Ilerleme, "Dikişler kalmalı");

        Vector2 uc = Yeri(gorev, "Nokta3");
        Kare(true, uc);
        for (int i = 1; i <= 8; i++) Kare(true, Vector2.Lerp(uc, Yeri(gorev, "Nokta4"), i / 16f));
        Assert.IsTrue(Gorunur(gorev, "Iplik"));
        Goruntu("dikme_iplik");
        Kare(false, uc);
        Assert.IsFalse(gorev.ParcaElde);
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator Paketleme()
    {
        yield return Baslat(Bolum2);
        Gorev gorev = Ac("Paketleme");
        TikVer(Yeri(gorev, "Kapak3"));
        Assert.IsTrue(Gorunur(gorev, "Kapak3"), "Sırası gelmeyen kapak kapanmaz");
        Vector2 ev = Yeri(gorev, "Fiyonk");
        Surukle(ev, Yeri(gorev, "FiyonkYeri"));
        Assert.AreEqual(ev, Yeri(gorev, "Fiyonk"), "Kapaklar açıkken fiyonk takılmaz");
        TikVer(Yeri(gorev, "Kapak1"));
        BakipGitsin();
        Assert.IsFalse(Gorunur(gorev, "Kapak1"), "Kapak kapalı kalmalı");
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator RobotPili()
    {
        yield return Baslat(Bolum3);
        var gorev = (RobotPiliGorevi)Ac("RobotPili");
        Vector2 ev = Yeri(gorev, "Pil1");
        Surukle(ev, Yeri(gorev, "PilYuvasi1"));
        Assert.AreEqual(ev, Yeri(gorev, "Pil1"), "Ters pil takılmaz, yerine döner");
        float aci = Parcasi(gorev, "Pil1").localEulerAngles.z;
        TikVer(ev);
        Assert.AreEqual(90f, Mathf.Abs(Mathf.DeltaAngle(aci, Parcasi(gorev, "Pil1").localEulerAngles.z)), 0.1f, "Tıklayınca çeyrek tur döner");
        while (gorev.Ilerleme == 0f) HareketYap(gorev);
        BakipGitsin();
        Assert.AreEqual(0.25f, gorev.Ilerleme, "Takılan pil kalmalı");
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator Tren()
    {
        yield return Baslat(Bolum1);
        Gorev gorev = Ac("Tren");
        Vector2 ev = Yeri(gorev, "Vagon1");
        Surukle(ev, Yeri(gorev, "Yuva2"));
        Assert.AreEqual(ev, Yeri(gorev, "Vagon1"), "Yanlış numaraya konan vagon geri döner");
        HareketYap(gorev);
        BakipGitsin();
        Assert.AreEqual(1f / 3f, gorev.Ilerleme, 0.001f, "Yerleşen vagon kalmalı");
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator Pamuk()
    {
        yield return Baslat(Bolum1);
        var gorev = (PamukGorevi)Ac("Pamuk");
        Vector2 ayi = Yeri(gorev, "Ayi");
        for (int i = 0; i < 20; i++) Kare(true, ayi);
        Kare(false, ayi);
        Assert.AreEqual(0f, gorev.Ilerleme, "Erken bırakmak doldurmaz");

        while (!gorev.Yesilde) Kare(true, ayi);
        DurumaKadar(NoelDurumu.Uyariyor, true, ayi);
        Kare(false, ayi); // uyarıda bırakan yakalanmaz
        NoelGelmesin();
        Assert.Greater(gorev.Ilerleme, 0f, "Yeşilde bırakınca dolmalı");
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator PamukBakistaSifirlanir()
    {
        yield return Baslat(Bolum1);
        var gorev = (PamukGorevi)Ac("Pamuk");
        BakipGitsin(true, Yeri(gorev, "Ayi"));
        Assert.AreEqual(0f, gorev.Doluluk);
        Assert.AreEqual(0f, gorev.Ilerleme);
        Assert.AreEqual(1, bolum.KalanHak, "Bakış başlarken basılı tutan yakalanır");
    }

    [UnityTest]
    public IEnumerator Ksilofon()
    {
        yield return Baslat(Bolum2);
        var gorev = (KsilofonGorevi)Ac("Ksilofon");
        TikVer(Yeri(gorev, "Cubuk1"));
        Assert.AreEqual(0f, gorev.Ilerleme, "Sıra gösterilirken basmak sayılmaz");
        while (gorev.Gosteriyor) Bekle(0.1f);
        int ilk = gorev.BeklenenCubuk;
        TikVer(Yeri(gorev, "Cubuk" + (ilk + 1)));
        Assert.AreNotEqual(ilk, gorev.BeklenenCubuk);

        TikVer(Yeri(gorev, "Cubuk" + (ilk + 1))); // aynı renge ikinci kez basmak yanlış
        Assert.IsTrue(gorev.Gosteriyor, "Yanlışta sıra baştan gösterilir");
        Assert.AreEqual(ilk, gorev.BeklenenCubuk);

        while (gorev.Gosteriyor) Bekle(0.1f);
        TikVer(Yeri(gorev, "Cubuk" + (ilk + 1)));
        BakipGitsin();
        Assert.IsTrue(gorev.Gosteriyor, "Bakıştan sonra o sıra baştan");
        Assert.AreEqual(ilk, gorev.BeklenenCubuk);
        BitirVeKontrolEt(gorev);
    }

    [UnityTest]
    public IEnumerator Kurma()
    {
        yield return Baslat(Bolum1);
        var gorev = (KurmaGorevi)Ac("Kurma");
        Vector2 merkez = Yeri(gorev, "Anahtar");
        for (int i = 0; i < 60; i++)
        {
            float aci = i * 8f * Mathf.Deg2Rad; // saatin tersine
            Kare(true, merkez + new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * 70f);
        }
        Kare(false, merkez);
        Assert.AreEqual(0f, gorev.Tur, "Ters yöne çevirmek sayılmaz");
        while (gorev.Tur < 1f) HareketYap(gorev);
        float tur = gorev.Tur;
        int puan = gorev.Puan;
        BakipGitsin();
        Assert.AreEqual(tur - 0.5f, gorev.Tur, 0.01f, "Yay yarım tur geri kaçmalı");
        Assert.AreEqual(puan, gorev.Puan, "Kazanılan puan düşmez");
        BitirVeKontrolEt(gorev);
    }

    // PLAN.md bölüm 4'teki "ikinci gelişinde" sayıları: oyun sonraki bölümde daha zor olmalı ve yine bitmeli.
    [UnityTest]
    public IEnumerator IkinciGelisiDahaZordur()
    {
        yield return Baslat(Bolum2);
        ZoruDene("Dikme", "dikisSayisi", 9);
        ZoruDene("Boyama", "fircaYaricapi", 17f);
        ZoruDene("Tren", "vagonSayisi", 4);
        yield return Baslat(Bolum3);
        ZoruDene("Paketleme", "kutuSayisi", 2);
        ZoruDene("Ksilofon", "notaSayilari", new[] { 3, 4, 5 });
        ZoruDene("Kurma", "gerekenTur", 6f);
    }

    private void ZoruDene(string ad, string alan, object beklenen)
    {
        Gorev gorev = Ac(ad);
        Assert.AreEqual(beklenen, gorev.GetType().GetField(alan, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(gorev), ad);
        OynaBitir(gorev, () => Goruntu("zor_" + ad));
        Bekle(1.2f);
    }

    [UnityTest]
    public IEnumerator KizakParlatma()
    {
        yield return Baslat(Bolum3);
        Gorev gorev = Ac("KizakParlatma");
        Surukle(new Vector2(-400f, 200f), new Vector2(400f, 200f));
        Assert.AreEqual(0f, gorev.Ilerleme, "Lekenin dışını ovmak sayılmaz");
        Surukle(Yeri(gorev, "Leke1") - new Vector2(40f, 0f), Yeri(gorev, "Leke1") + new Vector2(40f, 0f));
        float ilerleme = gorev.Ilerleme;
        Assert.Greater(ilerleme, 0f);
        BakipGitsin();
        Assert.AreEqual(ilerleme, gorev.Ilerleme, "Leke kaldığı kadar durmalı");
        BitirVeKontrolEt(gorev);
    }
}
#endif
