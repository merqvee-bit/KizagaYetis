#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// Oyunun bütünü: menü, hikâye, sonuç, bölüm geçişi, puan, seri, rozet, skor tablosu, kurabiye.
public class AkisTestleri : TestTemeli
{
    private static string Yazisi(string ad) => GameObject.Find(ad).GetComponentInChildren<TMP_Text>().text;

    [UnityTest]
    public IEnumerator MenudenUcBolumBitinceTabloyaGirilir()
    {
        yield return SahneAc(Menu);
        yield return null;
        Goruntu("menu_ana");
        LogoGorunmeli("ana menü");
        Assert.IsNotNull(Object.FindAnyObjectByType<MenuCanlandirma>(), "Menü katmanlı kurulmalı (elf nefes alır, Zzz süzülür)");
        Assert.IsNotNull(GameObject.Find("NoelBebekleri").GetComponent<GozHareketi>(), "Noel Baba'nın göz bebekleri oynar");
        Assert.IsNotNull(Object.FindAnyObjectByType<KarYagisi>(), "Menü penceresinde kar yağar");
        Assert.AreEqual("OynaDugmesi", Alttaki(GameObject.Find("OynaDugmesi").transform.position), "Görünmeyen ışık da tıklanır");
        var dugmeler = (RectTransform)GameObject.Find("Dugmeler").transform;
        var ilk = (RectTransform)dugmeler.GetChild(0);
        var son = (RectTransform)dugmeler.GetChild(dugmeler.childCount - 1);
        Assert.AreEqual(0f, ilk.localPosition.x - ilk.rect.width / 2f + son.localPosition.x + son.rect.width / 2f, 1f, "Düğme sırası ortada durmalı");
        foreach (RectTransform dugme in dugmeler) Assert.AreEqual(ilk.rect.size, dugme.rect.size, "Dört düğme aynı boyda olmalı");
        Assert.AreEqual("MuzikMenu", CalanMuzik());
        Tikla("OynaDugmesi");
        Assert.AreEqual(Ses.Dugme, Sesler.SonCalan);
        yield return null;
        Goruntu("menu_bolum_secimi");
        for (int no = 1; no <= 3; no++)
        {
            Transform zorluk = GameObject.Find("BolumKarti" + no).transform.Find("Resim/Zorluk");
            Assert.IsNotNull(zorluk, "Kartta zorluk yıldızları olmalı");
            Assert.AreEqual(3, zorluk.GetComponentsInChildren<Image>().Length - 2, "Üç yıldız (zemin ve iç hariç)");
        }
        foreach (string ad in new[] { "BolumKarti1", "GeriDugmesi" })
            Assert.AreEqual(ad, Alttaki(GameObject.Find(ad).transform.position));
        Assert.IsTrue(GameObject.Find("BolumKarti1").GetComponent<Button>().interactable);
        Assert.IsFalse(GameObject.Find("BolumKarti2").GetComponent<Button>().interactable, "2. bölüm kilitli başlar");
        Assert.IsFalse(GameObject.Find("BolumKarti3").GetComponent<Button>().interactable, "3. bölüm kilitli başlar");
        Tikla("BolumKarti1");

        int toplam = 0;
        for (int no = 1; no <= 3; no++)
        {
            yield return GecisiBekle("Bolum" + no);
            Assert.IsTrue(bolum.HikayeAcik, "Bölüm hikâye karesiyle başlar");
            Assert.AreEqual(no > 1, GameObject.Find("ZorlukUyarisi") != null, "2. ve 3. bölümde Noel Baba'nın sıklaştığı yazar");
            Goruntu("hikaye" + no);
            Assert.AreEqual("MuzikOyun", CalanMuzik());
            Assert.AreEqual(1, Object.FindObjectsByType<Sesler>(FindObjectsSortMode.None).Length, "Sahneler arasında tek ses çalar kalır");
            float sure = bolum.KalanSure;
            for (int i = 0; i < 100; i++) bolum.Ilerle(Sure, false, Vector2.zero);
            Assert.AreEqual(sure, bolum.KalanSure, "Hikâye okunurken süre akmaz");
            Tikla("HikayeDugmesi");
            Assert.IsFalse(bolum.HikayeAcik);

            HepsiniBitir();
            Assert.IsTrue(bolum.Kazandi);
            toplam += bolum.Skor;
            Assert.AreEqual(toplam, Kayit.Toplam);
            if (no == 3)
            {
                Assert.IsNull(GameObject.Find("SonucPaneli"), "Önce hediye karesi gelir");
                Assert.IsFalse(Kayit.RozetVar(Rozet.PaylasanKalp));
                yield return null;
                Assert.IsNull(GameObject.Find("ZorlukUyarisi"), "Hediye karesinde zorluk uyarısı olmaz");
                Goruntu("hikaye_son");
                Tikla("HikayeDugmesi");
                Assert.IsTrue(Kayit.RozetVar(Rozet.PaylasanKalp), "Hediyeyi veren rozeti alır");

                SonAnimasyonu anim = Object.FindAnyObjectByType<SonAnimasyonu>();
                Assert.IsNotNull(anim, "Hediyeden sonra kızak uçar");
                Assert.IsNull(GameObject.Find("SonucPaneli"), "Sonuç animasyondan sonra gelir");
                anim.Ilerle(1.6f - anim.Zaman);
                Goruntu("son_kalkis");
                anim.Ilerle(3.1f - anim.Zaman);
                Goruntu("son_ay");
                anim.Ilerle(5f - anim.Zaman);
                Goruntu("son_logo");
                LogoGorunmeli("son animasyon");
                anim.Ilerle(1.1f); // süre dolar
                Assert.IsNull(Object.FindAnyObjectByType<SonAnimasyonu>(), "Animasyon kendi biter");
            }
            Assert.IsNotNull(GameObject.Find("SonucPaneli"));
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(no != 2, GameObject.Find("RozetBildirimi") != null, "Bildirim sadece yeni rozette çıkar");
            Goruntu("sonuc_bolum" + no);
            LogoGorunmeli("sonuç " + no);
            Assert.AreEqual(toplam, Kayit.Skorlar().Single().skor, "Her bölümden sonra toplam tabloya yazılır, aynı yarış tek satırdır");
            Tikla("AnaDugme");
        }

        yield return null;
        Goruntu("isim_yazma");
        LogoGorunmeli("isim yazma");
        Assert.AreEqual(toplam, Kayit.Skorlar()[0].skor, "Toplam, isim yazılmadan önce de kayıtlı olmalı");
        GameObject.Find("IsimKutusu").GetComponent<TMP_InputField>().text = "Ayşegül";
        Tikla("KaydetDugmesi");
        yield return null;
        Goruntu("isim_kaydedildi");
        Assert.AreEqual("Ayşegül", Kayit.Skorlar()[0].isim);
        Tikla("MenuDugmesi");

        yield return GecisiBekle("Menu");
        Tikla("SkorlarDugmesi");
        yield return null;
        Goruntu("menu_skorlar");
        Assert.AreEqual(2, LogoGorunmeli("skor tablosu"), "Skor tablosunun kendi logosu perdenin önünde durur");
        Assert.AreEqual("Ayşegül", GameObject.Find("Satir1").transform.Find("Isim").GetComponent<TMP_Text>().text);
        Tikla("GeriDugmesi");
        Tikla("RozetlerDugmesi");
        yield return null;
        Goruntu("menu_rozetler_kazanilmis");
        Tikla("GeriDugmesi");
        Tikla("OynaDugmesi");
        yield return null;
        Goruntu("menu_bolum_secimi_acik");
        Assert.IsTrue(GameObject.Find("BolumKarti3").GetComponent<Button>().interactable);
    }

    [UnityTest]
    public IEnumerator SonAnimasyonuTiklayincaAtlanir()
    {
        yield return SahneAc(Bolum3);
        HepsiniBitir();
        yield return null;
        Tikla("HikayeDugmesi");
        Assert.IsNotNull(GameObject.Find("SonAnimasyonu"));
        Assert.IsNull(GameObject.Find("SonucPaneli"));
        Tikla("SonAnimasyonu");
        Assert.IsNull(GameObject.Find("SonAnimasyonu"));
        Assert.IsNotNull(GameObject.Find("SonucPaneli"), "Atlayınca sonuç hemen gelir");
    }

    private static int LogoGorunmeli(string ekran)
    {
        Image[] logolar = Object.FindObjectsByType<Image>(FindObjectsSortMode.None).Where(i => i.name == "ToyzzShopLogosu").ToArray();
        Assert.Greater(logolar.Length, 0, ekran + " ekranında logo yok");
        foreach (Image logo in logolar) Assert.IsTrue(logo.sprite != null && logo.preserveAspect, ekran + ": logonun oranı korunmalı");
        return logolar.Length;
    }

    private static string CalanMuzik() =>
        Object.FindAnyObjectByType<Sesler>().GetComponents<AudioSource>().Single(k => k.isPlaying && k.clip != null && k.clip.name.StartsWith("Muzik")).clip.name;

    // Her yazı Fredoka ile yazılmalı; fontta olmayan harf başka fonttan gelir ve kopuk görünür.
    [UnityTest]
    public IEnumerator ButunYazilarFredokadir()
    {
        foreach (string sahne in new[] { Menu, Bolum1, Bolum2, Bolum3 })
        {
            yield return SahneAc(sahne);
            foreach (TMP_Text yazi in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Assert.AreEqual("FredokaSDF", yazi.font.name, sahne + " " + yazi.name);
                foreach (char harf in yazi.text)
                    Assert.IsTrue(harf < ' ' || yazi.font.HasCharacter(harf, false, false), sahne + " " + yazi.name + ": " + harf);
            }
        }
    }

    [UnityTest]
    public IEnumerator RozetlerBastaSoluktur()
    {
        yield return SahneAc(Menu);
        Tikla("RozetlerDugmesi");
        yield return null;
        Goruntu("menu_rozetler_bos");
        RozetGosterimi[] rozetler = Object.FindObjectsByType<RozetGosterimi>(FindObjectsSortMode.None);
        Assert.AreEqual(3, rozetler.Length);
        foreach (RozetGosterimi rozet in rozetler)
            StringAssert.EndsWith("Soluk", rozet.GetComponentInChildren<Image>().name);
    }

    [UnityTest]
    public IEnumerator YakalaninceSeriBirdenBaslar()
    {
        yield return SahneAc(Bolum1);
        NoelGelmesin();
        Gorev dikme = Ac("Dikme");
        OynaBitir(dikme);
        Assert.AreEqual(1, bolum.Seri);
        Assert.AreEqual("Seri x1,1", Yazisi("SeriYazisi"));
        Assert.AreEqual("+300", Yazisi("KazancYazisi"));
        Bekle(1.2f);
        OynaBitir(Ac("Tren"));
        Assert.AreEqual(630, bolum.Skor, "İkinci oyun 1,1 ile çarpılır");
        Goruntu("seri_kazanc");
        Bekle(1.2f);

        Gorev kurma = Ac("Kurma");
        DurumaKadar(NoelDurumu.Bakiyor);
        bolum.Ilerle(Sure, true, pencere.Dunya(Yeri(kurma, "Anahtar")));
        Assert.AreEqual(1, bolum.Yakalanma);
        Assert.AreEqual(0, bolum.Seri);
        Assert.IsNull(GameObject.Find("SeriYazisi"));
        DurumaKadar(NoelDurumu.ArkasiDonuk);
        NoelGelmesin();
        OynaBitir(kurma);
        Assert.AreEqual(930, bolum.Skor, "Yakalandıktan sonraki oyun çarpansız");
        Bekle(1.2f);
        OynaBitir(Ac("Pamuk"));
        Bekle(1.2f);
        OynaBitir(Ac("Boyama"));
        Bekle(1.2f);
        Assert.IsTrue(bolum.Kazandi);
        Assert.IsFalse(Kayit.RozetVar(Rozet.GorunmezElf), "Yakalanan Görünmez Elf olamaz");
        Assert.AreEqual(1, bolum.KalanHak);
    }

    [UnityTest]
    public IEnumerator GecBitirenHizliEllerAlamaz()
    {
        yield return SahneAc(Bolum1);
        NoelGelmesin();
        while (bolum.KalanSure > 45f) bolum.Ilerle(Sure, false, Vector2.zero);
        HepsiniBitir();
        Assert.IsTrue(bolum.Kazandi);
        bool hizli = bolum.KalanSure >= Puanlama.HizliEllerSaniye;
        Assert.AreEqual(hizli, Kayit.RozetVar(Rozet.HizliEller), "Kalan " + bolum.KalanSure);
        Assert.IsFalse(hizli, "Bu test geç bitirmeyi denemeli; kalan " + bolum.KalanSure);
        Assert.IsTrue(Kayit.RozetVar(Rozet.GorunmezElf));
    }

    [UnityTest]
    public IEnumerator KurabiyeBesSaniyeKorurVeBirKezdir()
    {
        yield return SahneAc(Bolum1);
        Gorev gorev = Ac("Dikme");
        DurumaKadar(NoelDurumu.Bakiyor);
        Tikla("Kurabiye"); // bakarken bile kurtarır, düğmeye basmak ceza değil
        Assert.IsFalse(bolum.KurabiyeVar);
        Assert.AreEqual(NoelDurumu.KurabiyeYiyor, noel.Durum);
        Assert.AreEqual("x0", GameObject.Find("KurabiyeSayisi").GetComponent<TMP_Text>().text);

        float gecen = 0f;
        while (noel.Durum == NoelDurumu.KurabiyeYiyor && gecen < 20f)
        {
            if (gecen < 4f && !gorev.Bitti)
            {
                int no = gorev.ParcaElde ? 2 : 1; // iğne eldeyse bir sonraki noktaya git
                while (!Gorunur(gorev, "Nokta" + (gorev.ParcaElde ? no - 1 : no))) no++;
                bolum.Ilerle(Sure, true, pencere.Dunya(Yeri(gorev, "Nokta" + no)));
            }
            else bolum.Ilerle(Sure, false, Vector2.zero);
            if (Mathf.Abs(gecen - 2f) < Sure / 2f) Goruntu("kurabiye");
            gecen += Sure;
        }
        Assert.AreEqual(5f, gecen, 0.1f);
        Assert.AreEqual(0, bolum.Yakalanma);
        Assert.Greater(gorev.Ilerleme, 0.5f, "Noel Baba yerken oyun oynanabilmeli");

        Assert.AreEqual(NoelDurumu.ArkasiDonuk, noel.Durum, "Yedikten sonra gider");
        Tikla("Kurabiye");
        Assert.AreEqual(NoelDurumu.ArkasiDonuk, noel.Durum, "İkinci kurabiye yok");
    }

    [UnityTest]
    public IEnumerator KurabiyeNoelUzaktaykenDeVerilir()
    {
        yield return SahneAc(Bolum2);
        Transform gorunus = noel.transform.Find("Gorunus");
        Assert.IsFalse(gorunus.gameObject.activeSelf);
        Tikla("Kurabiye");
        Assert.Greater(gorunus.localPosition.x, 3f, "Sağdan gelir, birden belirmez");
        for (int i = 0; i < 60; i++) bolum.Ilerle(Sure, false, Vector2.zero);
        Assert.AreEqual(0f, gorunus.localPosition.x, 0.01f);
        Assert.IsTrue(gorunus.Find("NoelBaba_Yiyor").gameObject.activeSelf, "Yerken kendi çizimi görünür");
        Assert.IsFalse(gorunus.Find("Normal").gameObject.activeSelf, "Normal çizim altta kalmaz");
        DurumaKadar(NoelDurumu.Uyariyor);
        Assert.IsFalse(gorunus.Find("NoelBaba_Yiyor").gameObject.activeSelf);
        Assert.IsTrue(gorunus.Find("Normal").gameObject.activeSelf, "Sonraki gelişinde normal çizim döner");
    }

    // --- Kayıt kuralları ---

    [Test]
    public void SkorTablosuIlkBesiTutarEsitlikteOncekiUstte()
    {
        int[] skorlar = { 500, 900, 700, 900, 100, 800, 50 };
        for (int i = 0; i < skorlar.Length; i++)
        {
            Kayit.BolumuKaydet(1, skorlar[i]);
            bool girdi = Kayit.SkoruEkle("Oyuncu" + i);
            Assert.AreEqual(i != 6, girdi, "50 puan ilk 5'e giremez");
        }
        CollectionAssert.AreEqual(new[] { 900, 900, 800, 700, 500 }, Kayit.Skorlar().Select(s => s.skor));
        CollectionAssert.AreEqual(new[] { "Oyuncu1", "Oyuncu3", "Oyuncu5", "Oyuncu2", "Oyuncu0" }, Kayit.Skorlar().Select(s => s.isim));
    }

    [Test]
    public void ToplamUcBolumunToplamidirVeAyniYarisBirKezGirer()
    {
        Kayit.BolumuKaydet(1, 1000);
        Assert.AreEqual(2, Kayit.AcikBolum);
        Kayit.BolumuKaydet(2, 2000);
        Kayit.BolumuKaydet(3, 3000);
        Assert.AreEqual(6000, Kayit.Toplam);
        Kayit.SkoruEkle("Elf");
        Kayit.BolumuKaydet(3, 2500); // tekrar oynayıp daha az alan eski puanını korur
        Assert.AreEqual(6000, Kayit.Toplam);
        Kayit.BolumuKaydet(3, 3500);
        Kayit.SkoruEkle("Elf");
        Assert.AreEqual(1, Kayit.Skorlar().Count, "Aynı yarış tabloda bir kez durur");
        Assert.AreEqual(6500, Kayit.Skorlar()[0].skor);

        Kayit.BolumuKaydet(1, 1200); // yeni yarış
        Assert.AreEqual(1200, Kayit.Toplam);
        Assert.AreEqual(3500, Kayit.EnIyiPuan(3), "Yeni yarış kartlardaki en iyi puanı silmez");
        Assert.AreEqual(3, Kayit.AcikBolum, "Açılan bölüm kapanmaz");
    }

    [Test]
    public void BosVeUzunIsimDuzeltilir()
    {
        Kayit.BolumuKaydet(1, 1000);
        Kayit.SkoruEkle("Elf");
        Kayit.IsmiDegistir("   ");
        Assert.AreEqual(Kayit.VarsayilanIsim, Kayit.Skorlar()[0].isim);
        Kayit.IsmiDegistir("ÇokUzunBirİsimYazdım");
        Assert.AreEqual(Kayit.IsimBoyu, Kayit.Skorlar()[0].isim.Length);
    }
}
#endif
