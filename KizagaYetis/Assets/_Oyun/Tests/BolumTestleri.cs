#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// Bölümün kuralları: pencere, yakalanma, haklar, süre, duraklatma, ses, ekran oranı.
public class BolumTestleri : TestTemeli
{
    private static readonly Vector2 BosYer = new Vector2(-430f, -230f); // pencerenin boş köşesi

    [UnitySetUp]
    public IEnumerator Hazirla()
    {
        yield return SahneAc(Bolum1);
    }

    // Üç bölüm de gerçek Noel Baba ile, dikkatli oynayınca hiç yakalanmadan ve süresinde bitmeli.
    [UnityTest]
    public IEnumerator DikkatliOyuncuUcBolumuDeBitirir([Values(1, 2, 3)] int no)
    {
        yield return SahneAc(new[] { Bolum1, Bolum2, Bolum3 }[no - 1]);
        Goruntu("bolum" + no + "_baslangic");
        Assert.IsNotNull(GameObject.Find("SecYazisi"), "Başta ne yapılacağı yazmalı");
        Assert.IsNotNull(Object.FindAnyObjectByType<KarYagisi>(), "Pencerenin dışında kar yağmalı");
        Assert.IsNotNull(Object.FindAnyObjectByType<SpriteMask>(), "Kar sadece gökyüzünde görünür");
        int hak = bolum.KalanHak, oyun = 0, puan = 0;
        Assert.AreEqual(no == 1 ? 2 : 1, hak);
        Assert.AreEqual(new[] { 100f, 120f, 150f }[no - 1], bolum.KalanSure, 1f);
        foreach (Gorev gorev in Oyunlar())
        {
            puan += new[] { 300, 330, 360, 390, 420 }[oyun++]; // seri her oyunda 0,1 büyür
            Ac(gorev.name);
            while (!gorev.Bitti && !bolum.BolumBitti) HareketYap(gorev);
            Assert.AreEqual(puan, bolum.Skor, gorev.name + " bitince");
            if (oyun == 1)
            {
                YildizPatlamasi patlama = pencere.GetComponentInChildren<YildizPatlamasi>();
                Assert.IsTrue(patlama != null && patlama.Oynuyor, "Oyun bitince tikin çevresinde yıldız patlar");
                patlama.Ilerle(0.25f);
                if (no == 1) Goruntu("parilti_tik");
            }
            while (bolum.AcikGorev != null && !bolum.BolumBitti) Bekle(0.1f);
            if (oyun == 2) Goruntu("seri_oda" + no); // "Seri x1,2" kutusu üç odada da okunmalı
        }
        Debug.Log("ROBOT_BOLUM_KALAN " + no + ": " + bolum.KalanSure.ToString("0.0") + " sn");
        Assert.IsTrue(bolum.Kazandi);
        Assert.AreEqual(5, oyun);
        Assert.AreEqual(hak, bolum.KalanHak, "Uyarıda bırakan hiç yakalanmamalı");
        Assert.AreEqual(1800 + Mathf.CeilToInt(bolum.KalanSure) * 10 + hak * 200, bolum.Skor, "Süre ve hak puanı");
        Assert.AreEqual(bolum.Skor, Kayit.BolumPuani(no));
        Assert.IsTrue(Kayit.RozetVar(Rozet.GorunmezElf));
    }

    [UnityTest]
    public IEnumerator PencereAcilirDegisirVeYarimKalanBekler()
    {
        NoelGelmesin();
        Assert.IsNull(bolum.AcikGorev, "Bölüm pencere kapalı başlar");
        Assert.IsNull(GameObject.Find("PencereKapat"));

        Gorev dikme = Ac("Dikme");
        Surukle(Yeri(dikme, "Nokta1"), Yeri(dikme, "Nokta2"));
        Gorev tren = Ac("Tren"); // başka yuvaya basınca pencere o oyuna geçer
        Assert.IsFalse(dikme.gameObject.activeSelf);
        Assert.IsTrue(tren.gameObject.activeSelf);

        Tikla("PencereKapat");
        Assert.IsNull(GameObject.Find("SecYazisi"), "İlk oyundan sonra seçme yazısı geri gelmemeli");
        Assert.IsNull(bolum.AcikGorev);
        Assert.IsFalse(pencere.gameObject.activeSelf);

        Ac("Dikme");
        Assert.AreEqual(1f / 6f, dikme.Ilerleme, 0.001f, "Yarım oyun kaldığı yerde beklemeli");
        yield return null;
    }

    // Gerçek farede hangi nesnenin tıklanacağını sorar: pencerenin içi arayüzle örtülü olmamalı, X ve yuvalar tıklanmalı.
    [UnityTest]
    public IEnumerator ArayuzPencereninOnunuKapatmaz()
    {
        Ac("Dikme");
        yield return null;
        foreach (Vector2 nokta in new[] { Vector2.zero, new Vector2(-440f, 0f), new Vector2(380f, 100f), new Vector2(0f, 240f), new Vector2(0f, -240f) })
            Assert.IsNull(Alttaki(pencere.Dunya(nokta)), "Pencerenin içi serbest olmalı: " + nokta);
        Assert.AreEqual("PencereKapat", Alttaki(pencere.Dunya(new Vector2(430f, 234f))));
        Assert.AreEqual("GorevYuvasi3", Alttaki(GameObject.Find("GorevYuvasi3").transform.position));
        Assert.AreEqual("DugmeDurdur", Alttaki(GameObject.Find("DugmeDurdur").transform.position));
    }

    // Sahne Play'e basmadan da temiz görünsün: açılıp kapanan her şey kapalı kaydedilir.
    [Test]
    public void SahnedePanellerKapaliKayitli()
    {
        foreach (string yol in new[] { Bolum1, Bolum2, Bolum3 })
            KapaliMi(yol, "DuraklatmaPaneli", "SonucPaneli", "HikayePaneli", "IsimPaneli", "RozetBildirimi", "Yakalandin",
                "SeriYazisi", "KazancYazisi", "OyunPenceresi", "PencereKapat", "SeciliHalkasi", "Unlem", "YemeBalonu", "NoelBaba_Yiyor");
        KapaliMi(Menu, "BolumSecimiPaneli", "SkorPaneli", "RozetPaneli");
    }

    private static void KapaliMi(string yol, params string[] adlar)
    {
        string sahne = System.IO.File.ReadAllText(yol);
        foreach (string ad in adlar)
            StringAssert.IsMatch(@"m_Name: " + ad + @"\r?\n(  .*\r?\n)*?  m_IsActive: 0", sahne, yol + " " + ad);
    }

    [UnityTest]
    public IEnumerator ElfDonuncaRengiDegismez()
    {
        GameObject elf = GameObject.Find("Elf");
        var goz = elf.GetComponent<GozHareketi>();
        Assert.IsTrue(goz.enabled);
        DurumaKadar(NoelDurumu.Bakiyor);
        Assert.IsFalse(goz.enabled, "Donunca gözleri durmalı");
        foreach (SpriteRenderer parca in elf.GetComponentsInChildren<SpriteRenderer>())
            Assert.AreEqual(Color.white, parca.color, parca.name);
        yield return null;
    }

    [UnityTest]
    public IEnumerator BakarkenBosYereBasmakCezaDegil()
    {
        DurumaKadar(NoelDurumu.Bakiyor); // pencere kapalıyken
        bolum.Ilerle(Sure, true, Vector2.zero);
        bolum.Ilerle(Sure, false, Vector2.zero);

        Gorev gorev = Ac("Dikme"); // şeride basmak da ceza değil
        bolum.Ilerle(Sure, true, pencere.Dunya(BosYer));
        bolum.Ilerle(Sure, true, pencere.Dunya(Yeri(gorev, "Nokta1"))); // boş yerden basıp sürüklemek oyun değil
        bolum.Ilerle(Sure, false, pencere.Dunya(BosYer));
        Tikla("PencereKapat");
        bolum.Ilerle(Sure, false, Vector2.zero);

        Assert.AreEqual(NoelDurumu.Bakiyor, noel.Durum);
        Assert.AreEqual(2, bolum.KalanHak);
        Assert.AreEqual(0f, gorev.Ilerleme);
        yield return null;
    }

    [UnityTest]
    public IEnumerator BakarkenParcayaBasanBirKezYakalanir()
    {
        Gorev gorev = Ac("Dikme");
        Vector2 nokta = Yeri(gorev, "Nokta1");
        DurumaKadar(NoelDurumu.Bakiyor);
        for (int i = 0; i < 3; i++)
        {
            bolum.Ilerle(Sure, true, pencere.Dunya(nokta));
            bolum.Ilerle(Sure, false, pencere.Dunya(nokta));
        }
        Assert.AreEqual(NoelDurumu.Bakiyor, noel.Durum);
        Assert.AreEqual(1, bolum.KalanHak, "Aynı bakışta bir kez sayılır");
        Assert.AreEqual(Ses.Yakalandi, Sesler.SonCalan);
        Assert.AreEqual(0f, gorev.Ilerleme, "Yakalanınca dikiş olmaz");
        Goruntu("yakalandi");
        yield return null;
    }

    [UnityTest]
    public IEnumerator BakisBaslarkenParcaEldeyseYakalanir()
    {
        Gorev gorev = Ac("Tren");
        Vector2 ev = Yeri(gorev, "Vagon1");
        Surukle(ev, ev); // ısınma: sadece bas-bırak, yer değişmez
        bolum.Ilerle(Sure, true, pencere.Dunya(ev));
        bolum.Ilerle(Sure, true, pencere.Dunya(ev + new Vector2(60f, -40f)));
        DurumaKadar(NoelDurumu.Uyariyor, true, ev + new Vector2(60f, -40f));
        Assert.AreEqual(2, bolum.KalanHak, "Uyarıda ceza yok");
        DurumaKadar(NoelDurumu.Bakiyor, true, ev + new Vector2(60f, -40f));
        Assert.AreEqual(1, bolum.KalanHak);
        Assert.AreEqual(ev, Yeri(gorev, "Vagon1"), "Eldeki vagon yerine döner");
        yield return null;
    }

    [UnityTest]
    public IEnumerator UyaridaBirakanYakalanmaz()
    {
        Gorev gorev = Ac("Boyama");
        Kare(true, Vector2.zero);
        DurumaKadar(NoelDurumu.Uyariyor, true, Vector2.zero);
        Assert.AreEqual(Ses.Uyari, Sesler.SonCalan);
        float uyari = 0f;
        for (; uyari < 0.6f; uyari += Sure) bolum.Ilerle(Sure, false, pencere.Dunya(Vector2.zero));
        Goruntu("noel_uyari");
        for (; noel.Durum == NoelDurumu.Uyariyor; uyari += Sure) bolum.Ilerle(Sure, false, pencere.Dunya(Vector2.zero));
        Assert.AreEqual(2f, uyari, 0.1f, "Uyarı 2 saniye sürer");
        DurumaKadar(NoelDurumu.Bakiyor, false, Vector2.zero);
        Goruntu("noel_bakiyor");
        DurumaKadar(NoelDurumu.ArkasiDonuk);
        Assert.AreEqual(2, bolum.KalanHak);
        Assert.Greater(gorev.Ilerleme, 0f);
        yield return null;
    }

    [UnityTest]
    public IEnumerator UcuncuYakalanmadaBiter()
    {
        Gorev gorev = Ac("Dikme");
        Vector2 nokta = Yeri(gorev, "Nokta1");
        for (int kez = 1; kez <= 3; kez++)
        {
            DurumaKadar(NoelDurumu.Bakiyor);
            bolum.Ilerle(Sure, true, pencere.Dunya(nokta));
            Assert.AreEqual(Mathf.Max(0, 2 - kez), bolum.KalanHak);
            Assert.AreEqual(kez == 3, bolum.BolumBitti);
            if (kez < 3) DurumaKadar(NoelDurumu.ArkasiDonuk);
        }
        Assert.IsFalse(bolum.Kazandi);
        yield return null;
    }

    [UnityTest]
    public IEnumerator NoelBabaDuzKayarakGelirVeGider()
    {
        Transform gorunus = noel.transform.Find("Gorunus");
        Assert.IsFalse(gorunus.gameObject.activeSelf, "Başta dışarıda olmalı");
        DurumaKadar(NoelDurumu.Uyariyor);
        Assert.Greater(gorunus.localPosition.x, 3f, "Uyarı başında daha yolun başında olmalı");
        while (noel.Durum == NoelDurumu.Uyariyor)
        {
            bolum.Ilerle(Sure, false, Vector2.zero);
            DuzDurmali(gorunus);
        }
        Assert.AreEqual(0f, gorunus.localPosition.x, 0.01f, "Bakarken yerinde durmalı");
        DurumaKadar(NoelDurumu.ArkasiDonuk);
        for (int i = 0; i < 25; i++)
        {
            bolum.Ilerle(Sure, false, Vector2.zero);
            DuzDurmali(gorunus);
        }
        Assert.Greater(gorunus.localPosition.x, 0f, "Bakması bitince sağa kaymalı");
        for (int i = 0; i < 75; i++) bolum.Ilerle(Sure, false, Vector2.zero);
        Assert.IsFalse(gorunus.gameObject.activeSelf, "Çıkınca görünmemeli");
        yield return null;
    }

    private static void DuzDurmali(Transform gorunus)
    {
        Assert.AreEqual(0f, gorunus.localPosition.y, "Zıplamamalı");
        Assert.AreEqual(Quaternion.identity, gorunus.localRotation, "Sallanmamalı");
    }

    [UnityTest]
    public IEnumerator SureBitinceKaybedilirVeYenidenBaslar()
    {
        for (int i = 0; i < 6100 && !bolum.BolumBitti; i++) bolum.Ilerle(Sure, false, Vector2.zero);
        Assert.IsTrue(bolum.BolumBitti);
        Assert.IsFalse(bolum.Kazandi);
        Goruntu("sonuc_kaybetti");
        Assert.AreEqual(1, Kayit.AcikBolum, "Kaybedince sıradaki bölüm açılmaz");
        Assert.IsNull(GameObject.Find("YenidenDugmesi"), "Kaybedince tek düğme: Yeniden dene");
        Tikla("AnaDugme");
        yield return GecisiBekle("Bolum1");
        Assert.IsFalse(bolum.HikayeAcik, "Yeniden oynarken hikâye tekrar gösterilmez");
        Assert.IsFalse(bolum.BolumBitti);
        Assert.Greater(bolum.KalanSure, 95f);
    }

    [UnityTest]
    public IEnumerator DurdurmaDugmesiSureyiDurdururVeDevamEttirir()
    {
        Ac("Dikme");
        bolum.Ilerle(1f, false, Vector2.zero);
        float sure = bolum.KalanSure;
        Tikla("DugmeDurdur");
        Assert.IsTrue(bolum.Duraklatildi);
        yield return null;
        Goruntu("duraklatildi");
        for (int i = 0; i < 100; i++) bolum.Ilerle(Sure, true, Vector2.zero);
        Tikla("PencereKapat");
        Assert.IsNotNull(bolum.AcikGorev, "Duraklatılmışken pencere değişmez");
        Assert.AreEqual(sure, bolum.KalanSure, "Duraklatılmışken süre akmamalı");

        Tikla("DevamDugmesi");
        Assert.IsFalse(bolum.Duraklatildi);
        bolum.Ilerle(1f, false, Vector2.zero);
        Assert.Less(bolum.KalanSure, sure);

        Tikla("DugmeDurdur");
        Tikla("MenuDugmesi");
        yield return GecisiBekle("Menu");
    }

    // Noel Baba gelince bölüm müziği susar, onunki çalar; duraklatınca o da bekler, gidince bölüm müziği geri gelir.
    [UnityTest]
    public IEnumerator NoelBabaGelinceKendiMuzigiCalar()
    {
        AudioSource[] kaynaklar = Object.FindAnyObjectByType<Sesler>().GetComponents<AudioSource>();
        AudioSource muzik = System.Array.Find(kaynaklar, k => k.clip != null && k.clip.name == "MuzikOyun");
        float normal = muzik.volume;
        DurumaKadar(NoelDurumu.Uyariyor);
        AudioSource noelinki = System.Array.Find(kaynaklar, k => k.clip != null && k.clip.name == "Uyari");
        yield return new WaitForSecondsRealtime(0.6f);
        Assert.IsTrue(noelinki.isPlaying);
        Assert.AreEqual(0f, muzik.volume, 0.001f, "İki müzik üst üste binmez");

        Tikla("DugmeDurdur");
        yield return null;
        Assert.IsFalse(noelinki.isPlaying, "Duraklatınca Noel Baba'nın müziği de durur");
        Tikla("DevamDugmesi");
        yield return null;
        Assert.IsTrue(noelinki.isPlaying);

        DurumaKadar(NoelDurumu.ArkasiDonuk);
        NoelGelmesin();
        yield return new WaitForSecondsRealtime(1.5f);
        Assert.IsFalse(noelinki.isPlaying);
        Assert.AreEqual(normal, muzik.volume, 0.001f);
    }

    [UnityTest]
    public IEnumerator SesDugmesiSesiKapatirVeAcar()
    {
        var ses = Object.FindAnyObjectByType<SesDugmesi>();
        var dugme = ses.GetComponent<Button>();
        bool bastaAcik = ses.SesAcik;
        dugme.onClick.Invoke();
        Assert.AreEqual(!bastaAcik, ses.SesAcik);
        Assert.AreEqual(ses.SesAcik ? 1f : 0f, AudioListener.volume);
        Assert.AreEqual(ses.SesAcik ? "DugmeSes" : "DugmeSesKapali", ses.GetComponent<Image>().sprite.name);
        Goruntu("ses_" + (ses.SesAcik ? "acik" : "kapali"));
        dugme.onClick.Invoke(); // eski hâline döndür ki kayıtlı tercih bozulmasın
        Assert.AreEqual(bastaAcik, ses.SesAcik);
        yield return null;
    }

    [Test]
    public void EkranHerBoydaOnAltiyaDokuzKalir()
    {
        foreach (Vector2 ekran in new[] { new Vector2(1920, 1080), new Vector2(1366, 768), new Vector2(1280, 1024), new Vector2(2560, 1080), new Vector2(800, 600) })
        {
            Rect alan = EkranOrani.Hesapla(ekran.x, ekran.y);
            Assert.AreEqual(16f / 9f, alan.width * ekran.x / (alan.height * ekran.y), 0.001f, "Oran bozuldu: " + ekran);
            Assert.LessOrEqual(alan.xMax, 1.0001f);
            Assert.LessOrEqual(alan.yMax, 1.0001f);
        }
    }
}
#endif
