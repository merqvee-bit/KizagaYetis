using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Ana menü sahnesi: başlık, logo, düğmeler; bölüm seçimi, skor ve rozet panelleri.
public static partial class SahneKurucu
{
    private const float MenuDugmeEni = 300f, MenuDugmeBoyu = 92f; // dördü de aynı boy

    // Düğmelerin yüksekliği, logo ve ses yeri Sprites/Menu/YerlesimAnaMenu.json'dan okunur.
    // Dört düğme tek sıra hâlinde ekranın ortasına dizilir; tarayıcıda "Çıkış" gizlenince kalan üçü yeniden ortalanır.
    private static void MenuKur()
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera kamera = KameraKur();
        if (!MenuKatmanlariKur()) BoyluResim("AnaMenuCizimi", null, SpriteBul("Menu/AnaMenu"), 0f, 0f, 19.2f, 10.8f, -20);
        Transform t = TuvalKur(kamera);
        var menu = new GameObject("AnaMenu").AddComponent<AnaMenu>();

        TMP_Text baslik = Yazi("OyunAdi", t, "Kızağa Yetiş!", 140f, 0f, 448f, 1200f, 180f, TextAlignmentOptions.Center, "#FF3B47", true);
        if (beyazKenarliYazi != null) baslik.fontSharedMaterial = beyazKenarliYazi;

        List<YerlesimSatiri> yerler = YerlesimSatiri.Oku(SpriteKlasoru + "Menu/YerlesimAnaMenu.json");
        YerlesimSatiri ses = yerler.Find(s => s.ad == "DugmeSes");
        SesDugmesiKoy(t, ses.x * 100f, ses.y * 100f); // 1 birim = 100 arayüz pikseli
        YerlesimSatiri logoYeri = yerler.Find(s => s.ad == "LogoYeri");
        LogoKoy(t, logoYeri.x * 100f, logoYeri.y * 100f, logoYeri.en * 100f);
        Transform sira = Dizi("Dugmeler", t, 0f, yerler.Find(s => s.ad == "DugmeYesil").y * 100f, 1500f, 120f, true, 28f);
        DugmeKoy("SkorlarDugmesi", sira, "Skorlar", 0f, 0f, MenuDugmeEni, MenuDugmeBoyu, false, menu.SkorlariAc);
        DugmeKoy("OynaDugmesi", sira, "Oyna", 0f, 0f, MenuDugmeEni, MenuDugmeBoyu, true, menu.BolumleriAc);
        DugmeKoy("RozetlerDugmesi", sira, "Rozetler", 0f, 0f, MenuDugmeEni, MenuDugmeBoyu, false, menu.RozetleriAc);
        CikisKoy(sira, MenuDugmeEni, MenuDugmeBoyu);

        Bagla(menu, "bolumPaneli", BolumSecimiKur(t, menu));
        Bagla(menu, "skorPaneli", SkorPaneliKur(t, menu, logoYeri));
        Bagla(menu, "rozetPaneli", RozetPaneliKur(t, menu));
        SeslerKoy("MuzikMenu");
        EditorSceneManager.SaveScene(sahne, MenuYolu);
    }

    // Menü çizimi katman katman (Sprites/Menu/Menu*.png, yerleri YerlesimAnaMenuKatmanlar.json; sıra = çizim sırası).
    // Elf nefes alır (ayak ucundan büyür), Zzz süzülüp söner, Noel Baba'nın göz bebekleri arada sağa sola bakar,
    // pencerede kar yağar. Göz kapakları (MenuNoelKapaklar) bebeklerin önünde sabit durur. Dosya yoksa false döner.
    private static bool MenuKatmanlariKur()
    {
        List<YerlesimSatiri> katmanlar = YerlesimSatiri.Oku(SpriteKlasoru + "Menu/YerlesimAnaMenuKatmanlar.json");
        if (katmanlar.Count == 0) return false;
        var kok = new GameObject("AnaMenuCizimi").transform;
        var canlandirma = kok.gameObject.AddComponent<MenuCanlandirma>();
        foreach (YerlesimSatiri k in katmanlar)
        {
            Sprite sprite = SpriteBul("Menu/" + k.ad);
            if (sprite == null) { Debug.LogError("Menü katmanı bulunamadı: " + k.ad); continue; }
            int sira = -20 + k.sira;
            switch (k.ad)
            {
                case "MenuElf": // ayak ucu tezgâhın arkasında; nefes oradan büyür
                    var nefes = new GameObject("ElfNefes").transform;
                    nefes.SetParent(kok, false);
                    nefes.localPosition = new Vector3(k.x, k.y - k.boy / 2f, 0f);
                    BoyluResim(k.ad, nefes, sprite, 0f, k.boy / 2f, k.en, k.boy, sira);
                    Bagla(canlandirma, "elf", nefes);
                    break;
                case "MenuNoelBebekler": // GozHareketi yerel konumu kaydırır; çizimin yeri üst nesnede durur
                    var bebekKoku = new GameObject("NoelBebekleri");
                    bebekKoku.transform.SetParent(kok, false);
                    bebekKoku.transform.localPosition = new Vector3(k.x, k.y, 0f);
                    SpriteRenderer bebekler = BoyluResim(k.ad, bebekKoku.transform, sprite, 0f, 0f, k.en, k.boy, sira);
                    GozHareketi goz = GozKur(bebekKoku, bebekler.transform, 0f, 0.28f); // çizimde sola bakıyor; sağa kayabilir
                    SayiBagla(goz, "enAzBekleme", 1.2f);
                    SayiBagla(goz, "enCokBekleme", 3.5f);
                    SayiBagla(goz, "hiz", 0.7f);
                    break;
                case "MenuZzz":
                    Bagla(canlandirma, "zzz", BoyluResim(k.ad, kok, sprite, k.x, k.y, k.en, k.boy, sira));
                    break;
                default:
                    BoyluResim(k.ad, kok, sprite, k.x, k.y, k.en, k.boy, sira);
                    break;
            }
            if (k.ad == "MenuArkaPlan")
                KarKoy(SpriteKlasoru + "Menu/MenuArkaPlan.png", "Menu/KarMaskesiMenu", new Vector2(k.x, k.y), new Vector2(k.en, k.boy), sira);
        }
        return true;
    }

    // Bütün ekranı kaplar. Kart ve geri düğmesi yerleri Sprites/Menu/YerlesimBolumSecimi.json'dan okunur.
    // Kart çiziminde üç boş yer var: sol üstte madalya (numara), pembe şerit (bölümün adı), krem kutu (puan).
    private static GameObject BolumSecimiKur(Transform t, AnaMenu menu)
    {
        List<YerlesimSatiri> yerler = YerlesimSatiri.Oku(SpriteKlasoru + "Menu/YerlesimBolumSecimi.json");
        Transform kok = PerdeKoy("BolumSecimiPaneli", t, 1f);
        var arkaPlan = kok.GetComponent<Image>();
        arkaPlan.sprite = SpriteBul("Menu/BolumSecimiArkaPlan");
        arkaPlan.color = Color.white;
        var kar = new GameObject("Kar", typeof(RectTransform)).AddComponent<KarYagisi>(); // kartların ve başlığın arkasında
        Yerlestir(kar.gameObject, kok, 0f, 0f, 1920f, 1080f);
        KarAyarla(kar, new Vector2(1940f, 1100f), 80, 7f, 17f, 55f, 0, false);
        TMP_Text baslik = Yazi("Baslik", kok, "Bölüm seç", 110f, 0f, 400f, 900f, 150f, TextAlignmentOptions.Center, "#FF3B47", true);
        if (beyazKenarliYazi != null) baslik.fontSharedMaterial = beyazKenarliYazi;

        var kartlar = new Object[ayarlar.Length];
        var kilitler = new Object[ayarlar.Length];
        var puanlar = new Object[ayarlar.Length];
        for (int i = 0; i < ayarlar.Length; i++)
        {
            string ad = "BolumKarti" + (i + 1);
            YerlesimSatiri yer = yerler.Find(s => s.ad == ad);
            // Düğmenin kendisi kartın arkasındaki sarı ışık. Kart, madalya taştığı için çizimin 10 piksel sağ altında.
            Image isik = KutuKoy(ad, kok, "#FFFFFF", yer.x * 100f + 10f, yer.y * 100f - 10f, 500f, 660f, 52f, true);
            Transform kart = ResimKoy("Menu/" + ad, isik.transform, -10f, 10f, yer.en * 100f).transform;
            kart.name = "Resim"; // adı düğmeyle karışmasın
            KartYazilari(kart, i, "#7A3B12", "#FFFFFF", false);
            puanlar[i] = Yazi("Puan", kart, "Oyna!", 46f, 10f, -238f, 370f, 80f, TextAlignmentOptions.Center, "#A81E45", false);

            Transform kilit = ResimKoy("Menu/" + ad + "Kilitli", isik.transform, -10f, 10f, yer.en * 100f).transform;
            KartYazilari(kilit, i, "#5F6478", "#FFFFFF", true);
            Yazi("Yazi", kilit, "Kilitli", 46f, 10f, -238f, 370f, 80f, TextAlignmentOptions.Center, "#5F6478", false);
            kilit.gameObject.SetActive(false);

            var dugme = isik.gameObject.AddComponent<Button>();
            Tepki(dugme);
            UnityEventTools.AddIntPersistentListener(dugme.onClick, menu.BolumSec, i + 1);
            kartlar[i] = dugme;
            kilitler[i] = kilit.gameObject;
        }
        Yazi("Aciklama", kok, "Skor üç bölümün toplamıdır. 1. bölüm yeni yarış açar.", 32f, 0f, -420f, 1200f, 50f, TextAlignmentOptions.Center, "#3B4A8C", false);

        YerlesimSatiri geri = yerler.Find(s => s.ad == "DugmeGeri");
        Image geriResmi = Gorsel("DugmeGeri", "GeriDugmesi", kok, geri.x * 100f, geri.y * 100f, true);
        UnityEventTools.AddPersistentListener(geriResmi.gameObject.AddComponent<Button>().onClick, menu.Geri);

        ListeBagla(menu, "kartlar", kartlar);
        ListeBagla(menu, "kilitler", kilitler);
        ListeBagla(menu, "kartPuanlari", puanlar);
        kok.gameObject.SetActive(false);
        return kok.gameObject;
    }

    private static void KartYazilari(Transform kart, int i, string numaraRengi, string adRengi, bool kilitli)
    {
        Yazi("No", kart, (i + 1).ToString(), 64f, -186f, 267f, 90f, 90f, TextAlignmentOptions.Center, numaraRengi, false);
        Sigdir(Yazi("Ad", kart, ayarlar[i].ad, 42f, 10f, -112f, 380f, 70f, TextAlignmentOptions.Center, adRengi, false));
        ZorlukYildizlari(kart, i + 1, kilitli);
    }

    // Kartın sağ üst kenarında beyaz rozet içinde 3 yıldız; bölümün zorluğu kadarı dolu (1. bölüm 1, 3. bölüm 3).
    private static void ZorlukYildizlari(Transform kart, int dolu, bool kilitli)
    {
        Image zemin = KutuKoy("Zorluk", kart, kilitli ? "#5F6478" : "#E8A21A", 118f, 296f, 214f, 76f, 38f);
        KutuKoy("Ic", zemin.transform, "#FFFFFF", 0f, 0f, 202f, 64f, 32f);
        for (int s = 0; s < 3; s++)
        {
            bool dolar = s < dolu;
            var nesne = new GameObject("Yildiz" + (s + 1), typeof(Image));
            Yerlestir(nesne, zemin.transform, -62f + 62f * s, 1f, 54f, 54f);
            var resim = nesne.GetComponent<Image>();
            resim.sprite = yildiz;
            resim.raycastTarget = false;
            if (kilitli) resim.color = Renk(dolar ? "#8C93AA" : "#D3D6E0");
            else resim.color = Renk(dolar ? "#FFC02E" : "#E9D6AE");
        }
    }
    private static GameObject SkorPaneliKur(Transform t, AnaMenu menu, YerlesimSatiri logoYeri)
    {
        Transform govde = PanelKur("SkorPaneli", t, "Skor tablosu", 1.15f);
        TabloKur(govde);
        GeriKoy(govde, menu);
        LogoKoy(govde.parent, logoYeri.x * 100f, logoYeri.y * 100f, logoYeri.en * 100f); // ana menüdekiyle aynı yerde, perdenin önünde
        govde.parent.gameObject.SetActive(false);
        return govde.parent.gameObject;
    }

    private static GameObject RozetPaneliKur(Transform t, AnaMenu menu)
    {
        Transform govde = PanelKur("RozetPaneli", t, "Rozetler", 1.15f);
        string[] aciklamalar =
        {
            "Bir bölümü hiç yakalanmadan bitir.",
            "Bir bölümü en az " + Puanlama.HizliEllerSaniye + " saniye kala bitir.",
            "Son oyuncağı Noel Baba'ya ver.",
        };
        for (int i = 0; i < aciklamalar.Length; i++)
        {
            var kolon = new GameObject("RozetKolonu" + (i + 1), typeof(RectTransform));
            Yerlestir(kolon, govde, -256f + 256f * i, 25f, 240f, 380f);
            Yazi("Ad", kolon.transform, RozetAdlari[i], 32f, 0f, -20f, 250f, 44f, TextAlignmentOptions.Center, "#A81E45", false);
            TMP_Text aciklama = Yazi("Aciklama", kolon.transform, aciklamalar[i], 25f, 0f, -88f, 215f, 100f, TextAlignmentOptions.Center, "#8A3410", false);
            aciklama.textWrappingMode = TextWrappingModes.Normal;
            TMP_Text durum = Yazi("Durum", kolon.transform, "", 28f, 0f, -162f, 230f, 40f, TextAlignmentOptions.Center, "#39B294", false);
            RozetGosterimiEkle(kolon, (Rozet)i, 0f, 95f, 190f, durum);
        }
        GeriKoy(govde, menu);
        govde.parent.gameObject.SetActive(false);
        return govde.parent.gameObject;
    }

    private static void GeriKoy(Transform govde, AnaMenu menu) =>
        DugmeKoy("GeriDugmesi", govde, "Geri", 0f, -285f, 260f, 86f, false, menu.Geri);

    // Ses düğmesi bütün sahnelerde aynı; kapalıyken DugmeSesKapali çizimine döner.
    private static void SesDugmesiKoy(Transform t, float x, float y)
    {
        Image resim = Gorsel("DugmeSes", "DugmeSes", t, x, y, true);
        var ses = resim.gameObject.AddComponent<SesDugmesi>();
        Bagla(ses, "simge", resim);
        Bagla(ses, "acikResmi", ArayuzSprite("DugmeSes"));
        Bagla(ses, "kapaliResmi", ArayuzSprite("DugmeSesKapali"));
        UnityEventTools.AddPersistentListener(resim.gameObject.AddComponent<Button>().onClick, ses.Degistir);
    }
}
