using System.Collections.Generic;
using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

// Bölüm sahnesinin açılıp kapanan panelleri: duraklatma, hikâye, sonuç, isim yazma, rozet bildirimi.
// Hepsi kurulduktan sonra kapatılır; sahne dosyasına kapalı kaydedilir.
public static partial class SahneKurucu
{
    private static readonly string[] RozetAdlari = System.Array.ConvertAll((Rozet[])System.Enum.GetValues(typeof(Rozet)), RozetBildirimi.Ad);

    private static GameObject DuraklatmaKur(Transform t, BolumYoneticisi bolum, BolumAyari ayar)
    {
        Transform govde = PanelKur("DuraklatmaPaneli", t, "Duraklatıldı", 0.85f);
        Transform dugmeler = Dizi("Dugmeler", govde, 0f, 25f, 500f, 390f, false, 22f);
        DugmeKoy("DevamDugmesi", dugmeler, "Devam et", 0f, 0f, 440f, 104f, true, bolum.DuraklatDegistir);
        DugmeKoy("MenuDugmesi", dugmeler, "Ana menü", 0f, 0f, 440f, 104f, false, bolum.MenuyeDon);
        CikisKoy(dugmeler, 440f, 104f);
        Yazi("BolumAdi", govde, ayar.Baslik, 44f, 0f, -265f, 620f, 80f, TextAlignmentOptions.Center, "#8A3410", false);
        govde.parent.gameObject.SetActive(false);
        return govde.parent.gameObject;
    }

    private static void CikisKoy(Transform ust, float en, float boy, float x = 0f, float y = 0f)
    {
        Button dugme = DugmeKoy("CikisDugmesi", ust, "Çıkış", x, y, en, boy, false, null);
        var cikis = dugme.gameObject.AddComponent<CikisDugmesi>();
        UnityEventTools.AddPersistentListener(dugme.onClick, cikis.Cik);
    }

    // --- Hikâye ---

    // Bölümün zorluğu (1-3 yıldız = bölüm numarası). Hikâye karesinde 2. ve 3. bölümde uyarı çıkar.
    private static readonly string[] ZorlukUyarilari =
        { "", "Dikkat! Noel Baba artık daha sık bakıyor!", "Dikkat! Noel Baba daha da sık bakıyor!" };

    private static HikayePaneli HikayeKur(Transform t, BolumAyari ayar)
    {
        Transform kok = PerdeKoy("HikayePaneli", t, 0.9f);
        KutuKoy("Cerceve", kok, "#FFFFFF", 0f, 100f, 1176f, 672f, 34f);
        Image acilis = ResimKoy("Menu/Hikaye" + ayar.no, kok, 0f, 100f, 1152f); // 16:9
        Image son = ayar.no == Akis.BolumSayisi ? ResimKoy("Menu/HikayeSon", kok, 0f, 100f, 1152f) : null;

        KutuKoy("BaslikKenari", kok, "#FFFFFF", 0f, 440f, 760f, 96f, 46f);
        KutuKoy("BaslikZemini", kok, "#FF5C7A", 0f, 440f, 746f, 82f, 40f);
        TMP_Text baslik = Sigdir(Yazi("Baslik", kok, ayar.Baslik, 52f, 0f, 440f, 700f, 80f, TextAlignmentOptions.Center, "#FFFFFF", false));

        KutuKoy("YaziZemini", kok, "#FFE066", 0f, -310f, 1176f, 126f, 34f);
        TMP_Text hikaye = Yazi("Hikaye", kok, ayar.hikaye, 40f, 0f, -310f, 1140f, 116f, TextAlignmentOptions.Center, "#8A3410", false);
        hikaye.textWrappingMode = TextWrappingModes.Normal;
        Sigdir(hikaye);

        var panel = kok.gameObject.AddComponent<HikayePaneli>();
        if (ZorlukUyarilari[ayar.no - 1] != "") // resmin altındaki boş tezgâhın üstünde kırmızı şerit
        {
            Image uyari = KutuKoy("ZorlukUyarisi", kok, "#FFFFFF", 0f, -160f, 860f, 92f, 46f);
            KutuKoy("Zemin", uyari.transform, "#FF3B47", 0f, 0f, 846f, 78f, 39f);
            DaireKoy("UnlemZemini", uyari.transform, "#FFFFFF", -380f, 0f, 58f);
            Yazi("Unlem", uyari.transform, "!", 46f, -380f, 2f, 58f, 58f, TextAlignmentOptions.Center, "#FF3B47", false);
            Sigdir(Yazi("Yazi", uyari.transform, ZorlukUyarilari[ayar.no - 1], 40f, 30f, 1f, 740f, 70f, TextAlignmentOptions.Center, "#FFFFFF", false));
            Bagla(panel, "zorlukUyarisi", uyari.gameObject);
        }
        Button dugme = DugmeKoy("HikayeDugmesi", kok, "Başla!", 0f, -448f, 420f, 110f, true, panel.Devam);
        Bagla(panel, "baslikYazisi", baslik);
        Bagla(panel, "hikayeYazisi", hikaye);
        Bagla(panel, "dugmeYazisi", YaziBul(dugme.transform, "Yazi"));
        Bagla(panel, "acilisResmi", acilis.gameObject);
        if (son != null) Bagla(panel, "sonResmi", son.gameObject);
        kok.gameObject.SetActive(false);
        return panel;
    }

    // --- Son animasyon (sadece 3. bölüm) ---

    // Parçalar ve ilk yerleri Sprites/Menu/YerlesimSon.json'dan (birim; 1 birim = 100 arayüz pikseli).
    // Gökyüzü, ay ve tepeler yerinde durur; kızak yıldız iziyle birlikte uçar; sonda logo ve söz çıkar.
    private static SonAnimasyonu SonAnimasyonuKur(Transform t)
    {
        List<YerlesimSatiri> yerler = YerlesimSatiri.Oku(SpriteKlasoru + "Menu/YerlesimSon.json");
        Transform kok = PerdeKoy("SonAnimasyonu", t, 1f); // bütün ekranı örter, tıklanınca atlar
        var anim = kok.gameObject.AddComponent<SonAnimasyonu>();
        var atla = kok.gameObject.AddComponent<Button>();
        atla.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(atla.onClick, anim.Atla);

        foreach (string ad in new[] { "SonGokyuzu", "SonAy", "SonTepelerArka", "SonTepelerOn" })
        {
            YerlesimSatiri yer = yerler.Find(s => s.ad == ad);
            if (yer != null) ResimKoy("Menu/" + ad, kok, yer.x * 100f, yer.y * 100f, yer.en * 100f);
        }
        var taneler = new GameObject("IzTaneleri", typeof(RectTransform));
        Yerlestir(taneler, kok, 0f, 0f, 1920f, 1080f);

        YerlesimSatiri kizakYeri = yerler.Find(s => s.ad == "SonKizak") ?? new YerlesimSatiri { en = 7.23f };
        YerlesimSatiri izYeri = yerler.Find(s => s.ad == "SonYildizIzi") ?? new YerlesimSatiri { x = -8f, en = 10.79f };
        var kizak = new GameObject("Kizak", typeof(RectTransform));
        Yerlestir(kizak, kok, 0f, 0f, 10f, 10f);
        Image iz = ResimKoy("Menu/SonYildizIzi", kizak.transform, (izYeri.x - kizakYeri.x) * 100f, (izYeri.y - kizakYeri.y) * 100f, izYeri.en * 100f);
        ResimKoy("Menu/SonKizak", kizak.transform, 0f, 0f, kizakYeri.en * 100f);

        // Sondaki kart: logo ve Toyzz Shop'un sözü.
        var kapanis = new GameObject("Kapanis", typeof(RectTransform), typeof(CanvasGroup));
        Yerlestir(kapanis, kok, 0f, 10f, 1240f, 500f);
        KutuKoy("Kenar", kapanis.transform, "#FF5C7A", 0f, 0f, 1240f, 500f, 48f);
        KutuKoy("Kart", kapanis.transform, "#FFFFFF", 0f, 0f, 1216f, 476f, 40f);
        if (logo != null)
        {
            var logoNesnesi = new GameObject("ToyzzShopLogosu", typeof(Image));
            Yerlestir(logoNesnesi, kapanis.transform, 0f, 78f, 640f, 270f);
            var resim = logoNesnesi.GetComponent<Image>();
            resim.sprite = logo;
            resim.preserveAspect = true;
            resim.raycastTarget = false;
        }
        Yazi("Marka", kapanis.transform, "Toyzz Shop:", 50f, 0f, -98f, 1160f, 70f, TextAlignmentOptions.Center, "#E8202A", false);
        Sigdir(Yazi("Soz", kapanis.transform, "Oyuncak emek ister, paylaşınca güzelleşir.", 52f, 0f, -172f, 1160f, 76f, TextAlignmentOptions.Center, "#8A3410", false));

        Bagla(anim, "kizak", kizak.transform);
        Bagla(anim, "iz", iz.gameObject.AddComponent<CanvasGroup>());
        Bagla(anim, "izTaneleri", taneler.transform);
        Bagla(anim, "parilti", ArayuzSprite("Parilti"));
        Bagla(anim, "kapanis", kapanis.GetComponent<CanvasGroup>());
        kok.gameObject.SetActive(false);
        return anim;
    }

    // --- Sonuç ve isim ---

    private static SonucEkrani SonucKur(Transform t)
    {
        Transform govde = PanelKur("SonucPaneli", t, "Yetiştin!", 1f);
        Transform perde = govde.parent;

        // Krem alan: solda puanın dökümü, sağda rozetler
        TMP_Text etiketler = Yazi("Etiketler", govde, "Oyuncaklar\nSeri bonusu\nKalan süre\nKalan hak\nBölüm puanı\nToplam puan", 37f, -245f, 60f, 260f, 320f, TextAlignmentOptions.Left, "#8A3410", false);
        TMP_Text degerler = Yazi("Degerler", govde, "0\n0\n0\n0\n0\n0", 37f, -45f, 60f, 150f, 320f, TextAlignmentOptions.Right, "#8A3410", false);
        TMP_Text mesaj = Sigdir(Yazi("Mesaj", govde, "", 32f, -175f, -138f, 400f, 50f, TextAlignmentOptions.Center, "#39B294", false));
        KutuKoy("Cizgi", govde, "#FFD23F", 55f, 25f, 6f, 350f, 3f);
        for (int i = 0; i < RozetAdlari.Length; i++)
        {
            float y = 145f - 120f * i;
            var satir = new GameObject("RozetSatiri" + (i + 1), typeof(RectTransform));
            Yerlestir(satir, govde, 225f, y, 320f, 110f);
            Yazi("Ad", satir.transform, RozetAdlari[i].Replace(" ", "\n"), 30f, 65f, 0f, 200f, 100f, TextAlignmentOptions.Left, "#8A3410", false);
            RozetGosterimiEkle(satir, (Rozet)i, -105f, 0f, 112f, null);
        }

        var sonuc = perde.gameObject.AddComponent<SonucEkrani>();
        Button anaDugme = DugmeKoy("AnaDugme", govde, "Sıradaki bölüm", 0f, -227f, 420f, 90f, true, sonuc.AnaDugme);
        Transform dugmeler = Dizi("Dugmeler", govde, 0f, -317f, 720f, 74f, true, 18f);
        Button yeniden = DugmeKoy("YenidenDugmesi", dugmeler, "Yeniden oyna", 0f, 0f, 264f, 72f, false, sonuc.YenidenOyna);
        DugmeKoy("MenuDugmesi", dugmeler, "Ana menü", 0f, 0f, 200f, 72f, false, sonuc.MenuyeDon);
        CikisKoy(dugmeler, 150f, 72f);
        LogoKoy(perde, 710f, -440f, 375f);
        YildizPatlamasi patlama = PatlamaKoy(perde, 0f, 280f, 22, 620f, 84f, 0); // başlığın çevresinde, tikinkinden büyük
        patlama.transform.SetSiblingIndex(0); // panelin arkasından taşar, puan yazılarını örtmez
        patlama.gameObject.SetActive(false);
        Bagla(sonuc, "patlama", patlama);

        Bagla(sonuc, "baslikYazisi", YaziBul(govde, "Baslik"));
        Bagla(sonuc, "etiketler", etiketler);
        Bagla(sonuc, "degerler", degerler);
        Bagla(sonuc, "mesajYazisi", mesaj);
        Bagla(sonuc, "anaDugmeYazisi", YaziBul(anaDugme.transform, "Yazi"));
        Bagla(sonuc, "yenidenDugmesi", yeniden.gameObject);
        Bagla(sonuc, "isimPaneli", IsimKur(t));
        perde.gameObject.SetActive(false);
        return sonuc;
    }

    // Rozetin canlı ve soluk çizimi üst üste durur; RozetGosterimi birini gösterir.
    private static void RozetGosterimiEkle(GameObject nesne, Rozet rozet, float x, float y, float en, TMP_Text durum)
    {
        var gosterim = nesne.AddComponent<RozetGosterimi>();
        TamSayiBagla(gosterim, "rozet", (int)rozet);
        Bagla(gosterim, "canli", ResimKoy("Arayuz/Rozet" + rozet, nesne.transform, x, y, en).gameObject);
        Bagla(gosterim, "soluk", ResimKoy("Arayuz/Rozet" + rozet + "Soluk", nesne.transform, x, y, en).gameObject);
        if (durum != null) Bagla(gosterim, "durumYazisi", durum);
    }

    private static IsimPaneli IsimKur(Transform t)
    {
        Transform govde = PanelKur("IsimPaneli", t, "Skor tablosu", 1f);
        Transform perde = govde.parent;
        SkorTablosu tablo = TabloKur(govde);
        var panel = perde.gameObject.AddComponent<IsimPaneli>();

        var satir = new GameObject("IsimSatiri", typeof(RectTransform));
        Yerlestir(satir, govde, 0f, -227f, 700f, 90f);
        Yazi("Etiket", satir.transform, "Adın:", 40f, -275f, 0f, 120f, 80f, TextAlignmentOptions.Right, "#8A3410", false);
        TMP_InputField kutuAlani = GirisKutusu(satir.transform, -45f, 0f, 310f, 76f);
        DugmeKoy("KaydetDugmesi", satir.transform, "Kaydet", 230f, 0f, 210f, 84f, true, panel.Kaydet);
        TMP_Text mesaj = Sigdir(Yazi("Mesaj", govde, "", 36f, 0f, -227f, 560f, 80f, TextAlignmentOptions.Center, "#8A3410", false));
        mesaj.gameObject.SetActive(false);
        DugmeKoy("MenuDugmesi", govde, "Ana menü", 0f, -317f, 260f, 72f, false, panel.MenuyeDon);
        LogoKoy(perde, 710f, -440f, 375f);

        Bagla(panel, "tablo", tablo);
        Bagla(panel, "isimSatiri", satir);
        Bagla(panel, "isimKutusu", kutuAlani);
        Bagla(panel, "mesajYazisi", mesaj);
        perde.gameObject.SetActive(false);
        return panel;
    }

    private static TMP_InputField GirisKutusu(Transform ust, float x, float y, float en, float boy)
    {
        Image dis = KutuKoy("IsimKutusu", ust, "#FFFFFF", x, y, en, boy, 22f, true);
        var alan = new GameObject("YaziAlani", typeof(RectTransform), typeof(RectMask2D));
        Yerlestir(alan, dis.transform, 0f, 0f, en - 36f, boy - 8f);
        TMP_Text ipucu = Yazi("Ipucu", alan.transform, "Adını yaz", 40f, 0f, 0f, en - 36f, boy - 8f, TextAlignmentOptions.Left, "#C9B79A", false);
        TMP_Text yazi = Yazi("Yazi", alan.transform, "", 40f, 0f, 0f, en - 36f, boy - 8f, TextAlignmentOptions.Left, "#2E1C45", false);

        var giris = dis.gameObject.AddComponent<TMP_InputField>();
        giris.targetGraphic = dis;
        giris.textViewport = (RectTransform)alan.transform;
        giris.textComponent = yazi;
        giris.placeholder = ipucu;
        giris.fontAsset = font;
        giris.pointSize = 40f;
        giris.characterLimit = Kayit.IsimBoyu;
        giris.lineType = TMP_InputField.LineType.SingleLine;
        giris.richText = false;
        giris.customCaretColor = true;
        giris.caretColor = Renk("#A81E45");
        giris.caretWidth = 3;
        giris.selectionColor = Renk("#FFE14D");
        return giris;
    }

    // İlk 5 skorun satırları; ana menüde de kullanılır.
    private static SkorTablosu TabloKur(Transform govde)
    {
        var zeminler = new Object[Kayit.TabloBoyu];
        var isimler = new Object[Kayit.TabloBoyu];
        var puanlar = new Object[Kayit.TabloBoyu];
        var kok = new GameObject("Tablo", typeof(RectTransform));
        Yerlestir(kok, govde, 0f, 25f, 760f, 380f);
        for (int i = 0; i < Kayit.TabloBoyu; i++)
        {
            Image satir = KutuKoy("Satir" + (i + 1), kok.transform, "#FFEBD0", 0f, 148f - 74f * i, 740f, 66f, 22f);
            DaireKoy("Sira", satir.transform, "#FF5C7A", -330f, 0f, 52f);
            Yazi("SiraYazisi", satir.transform, (i + 1).ToString(), 34f, -330f, 0f, 60f, 60f, TextAlignmentOptions.Center, "#FFFFFF", false);
            TMP_Text isim = Yazi("Isim", satir.transform, "-", 38f, -80f, 0f, 400f, 60f, TextAlignmentOptions.Left, "#8A3410", false);
            isim.richText = false; // oyuncunun yazdığı isim biçim kodu sayılmasın
            TMP_Text puan = Yazi("Puan", satir.transform, "", 38f, 230f, 0f, 240f, 60f, TextAlignmentOptions.Right, "#A81E45", false);
            zeminler[i] = satir;
            isimler[i] = isim;
            puanlar[i] = puan;
        }
        var tablo = kok.AddComponent<SkorTablosu>();
        ListeBagla(tablo, "zeminler", zeminler);
        ListeBagla(tablo, "isimler", isimler);
        ListeBagla(tablo, "puanlar", puanlar);
        RenkBagla(tablo, "normalRenk", "#FFEBD0");
        RenkBagla(tablo, "vurguRengi", "#FFE14D");
        return tablo;
    }

    // --- Rozet bildirimi ---

    private static RozetBildirimi BildirimKur(Transform t)
    {
        Image dis = KutuKoy("RozetBildirimi", t, "#FFFFFF", 0f, 455f, 640f, 142f, 40f);
        KutuKoy("Zemin", dis.transform, "#7B4FC9", 0f, 0f, 624f, 126f, 34f);
        var ikonlar = new Object[RozetAdlari.Length];
        for (int i = 0; i < ikonlar.Length; i++) ikonlar[i] = ResimKoy("Arayuz/Rozet" + (Rozet)i, dis.transform, -240f, 0f, 120f).gameObject;
        Yazi("Ustyazi", dis.transform, "Yeni rozet kazandın!", 34f, 60f, 30f, 440f, 50f, TextAlignmentOptions.Left, "#FFE14D", false);
        TMP_Text ad = Yazi("Ad", dis.transform, RozetAdlari[0], 52f, 60f, -22f, 440f, 66f, TextAlignmentOptions.Left, "#FFFFFF", false);
        ResimKoy("Arayuz/Parilti", dis.transform, -296f, 48f, 44f);
        ResimKoy("Arayuz/Parilti", dis.transform, 280f, 36f, 56f);
        ResimKoy("Arayuz/Parilti", dis.transform, 250f, -36f, 34f);
        YildizPatlamasi patlama = PatlamaKoy(dis.transform, -240f, 0f, 16, 300f, 66f, 0); // rozet ikonunun çevresinde
        patlama.gameObject.SetActive(false);

        var bildirim = dis.gameObject.AddComponent<RozetBildirimi>();
        Bagla(bildirim, "patlama", patlama);
        ListeBagla(bildirim, "ikonlar", ikonlar);
        Bagla(bildirim, "adYazisi", ad);
        dis.gameObject.SetActive(false);
        return bildirim;
    }
}
