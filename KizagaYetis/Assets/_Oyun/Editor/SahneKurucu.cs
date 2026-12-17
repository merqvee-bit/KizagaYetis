using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ana menüyü ve üç bölümü çizimlerle kurar. Sadece editörde çalışır, oyunun içine girmez.
// DİKKAT: Yeniden çalıştırınca bu sahnelerin üstüne yazar; sahnede elle yapılan değişiklik kaybolur.
// Kaybolmayanlar: oyunların zorluk sayıları (Prefabs/Gorev) ve bölümlerin süre, hak, hikâye ayarları (Ayarlar/Bolum1-3).
// Konumlar Unity birimiyle: ekran 19,2 x 10,8 birim, orta nokta (0,0). Arayüz 1920 x 1080 piksel, orta nokta (0,0).
// Dosyalar: bu dosya bölüm sahnesi, SahneKurucuPaneller paneller, SahneKurucuMenu ana menü, SahneKurucuYardimci ortak araçlar.
public static partial class SahneKurucu
{
    private const string SpriteKlasoru = "Assets/_Oyun/Sprites/";
    private const string FontKlasoru = "Assets/_Oyun/Fonts/";
    private const string AyarKlasoru = "Assets/_Oyun/Ayarlar/";
    private const string SahneKlasoru = "Assets/_Oyun/Scenes/";
    public const string MenuYolu = SahneKlasoru + "Menu.unity";
    public static string BolumYolu(int no) => SahneKlasoru + "Bolum" + no + ".unity";

    // Görev şeridi: Zaman kutusuyla aynı genişlikte, ekranın altına kadar (piksel x 27-363, y 130-1055).
    private const float SeritX = -765f, SeritY = -52f, SeritEn = 339f, SeritBoy = 928f;
    // Yuvalar çapraz dizilir: sol, sağ, sol, sağ, orta. Konumlar şeridin ortasına göre.
    private static readonly Vector2[] YuvaYerleri =
        { new Vector2(-75f, 356f), new Vector2(75f, 224f), new Vector2(-75f, 92f), new Vector2(75f, -40f), new Vector2(0f, -172f) };
    private static readonly Vector2 PencereYeri = new Vector2(0.9f, -1.72f); // sarı alanın ortası: piksel 1050, 712
    private const float PencereOlcegi = 7f / 900f; // çizimde 900 olan en, ekranda 700 piksel

    // Bölümlerin oyunları (PLAN.md bölüm 5). "Zor" yazan, oyunun ikinci gelişidir (PLAN.md bölüm 4).
    private static readonly string[][] BolumOyunlari =
    {
        new[] { "Dikme", "Boyama", "Pamuk", "Kurma", "Tren" },
        new[] { "Paketleme", "TrenZor", "Ksilofon", "BoyamaZor", "DikmeZor" },
        new[] { "RobotPili", "KizakParlatma", "KurmaZor", "PaketlemeZor", "KsilofonZor" },
    };

    private static Sprite kare;
    private static Sprite daire;
    private static Sprite kutu;
    private static Sprite yildiz; // beş köşeli beyaz yıldız: zorluk, parıltı
    private static Sprite logo; // Toyzz Shop; dosya yoksa null
    private static BolumAyari[] ayarlar; // static: yeni sahne açılınca Unity bellekten atmasın
    private static TMP_FontAsset font;
    private static Material kenarliYazi;
    private static Material beyazKenarliYazi; // "YAKALANDIN!" ve oyunun adı
    private static Material yesilKenarliYazi; // kurabiyenin yanındaki "x1"

    [MenuItem("Kizaga Yetis/Sahneleri yeniden kur")]
    public static void Kur()
    {
        Directory.CreateDirectory(SahneKlasoru);
        kare = SpriteUret("Kare", (x, y) => 1f, 0);
        daire = SpriteUret("Daire", (x, y) => Mathf.Clamp01(128f - Vector2.Distance(new Vector2(x, y), Vector2.one * 128f)), 0);
        kutu = SpriteUret("Kutu", (x, y) => Mathf.Clamp01(KoseYaricapi + 0.5f - KoseUzakligi(x, y)), KoseYaricapi);
        yildiz = SpriteUret("Yildiz", YildizSaydamligi, 0);
        logo = LogoHazirla();
        FontHazirla();

        ayarlar = AyarlariHazirla();
        for (int i = ayarlar.Length - 1; i >= 0; i--) BolumKur(ayarlar[i], BolumOyunlari[i]);
        MenuKur(); // sonda: editörde açık kalan sahne bu olsun
        EditorBuildSettings.scenes = new[] { MenuYolu, BolumYolu(1), BolumYolu(2), BolumYolu(3) }
            .Select(yol => new EditorBuildSettingsScene(yol, true)).ToArray();

        PlayerSettings.productName = "Kizaga Yetis";
        AcilisAyarla();
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; // her ekrana sığar; 16:9'u EkranOrani korur
        PlayerSettings.resizableWindow = true;
        PlayerSettings.WebGL.template = "PROJECT:KizagaYetis"; // tarayıcı penceresine sığan sayfa
        AssetDatabase.SaveAssets();
        Debug.Log("SAHNE_KURULDU");
    }

    [MenuItem("Kizaga Yetis/Oyna/Ana menu")]
    private static void MenuOyna() => Oyna(MenuYolu);
    [MenuItem("Kizaga Yetis/Oyna/Bolum 1")]
    private static void Bolum1Oyna() => Oyna(BolumYolu(1));
    [MenuItem("Kizaga Yetis/Oyna/Bolum 2")]
    private static void Bolum2Oyna() => Oyna(BolumYolu(2));
    [MenuItem("Kizaga Yetis/Oyna/Bolum 3")]
    private static void Bolum3Oyna() => Oyna(BolumYolu(3));

    private static void Oyna(string yol)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(yol);
        EditorApplication.EnterPlaymode();
    }

    // Editördeki kilitleri, rozetleri ve skorları siler: oyunu ilk kez açan biri gibi denemek için.
    [MenuItem("Kizaga Yetis/Kaydi sifirla")]
    private static void KaydiSifirla()
    {
        Kayit.Sifirla();
        Debug.Log("Kayıt silindi: bölümler kilitli, rozet ve skor yok.");
    }

    // Ayar dosyası yoksa PLAN.md bölüm 5'teki sayılarla oluşturur; varsa dokunmaz.
    private static BolumAyari[] AyarlariHazirla()
    {
        Directory.CreateDirectory(AyarKlasoru);
        return new[]
        {
            AyarHazirla(1, "Oyuncak atölyesi", 100f, 2, 2.5f, 5.5f, "Eyvah, uyuyakaldım! Oyuncaklar yarım kaldı."),
            AyarHazirla(2, "Paketleme odası", 120f, 1, 2.5f, 5f, "Oyuncaklar hazır. Şimdi onları hediyeye çevirme zamanı!"),
            AyarHazirla(3, "Kızak garajı", 150f, 1, 2f, 4.5f, "Kızak kalkmak üzere! Son bir oyuncak kaldı...",
                "Bu da senin için Noel Baba. Emek verdiğin oyuncak, paylaşınca güzelleşir."),
        };
    }

    private static BolumAyari AyarHazirla(int no, string ad, float sure, int hak, float enAzAra, float enCokAra, string hikaye, string sonHikaye = "")
    {
        string yol = AyarKlasoru + "Bolum" + no + ".asset";
        var ayar = AssetDatabase.LoadAssetAtPath<BolumAyari>(yol);
        if (ayar != null) return ayar;
        ayar = ScriptableObject.CreateInstance<BolumAyari>();
        ayar.no = no;
        ayar.ad = ad;
        ayar.sure = sure;
        ayar.hak = hak;
        ayar.noelEnAzAra = enAzAra;
        ayar.noelEnCokAra = enCokAra;
        ayar.hikaye = hikaye;
        ayar.sonHikaye = sonHikaye;
        AssetDatabase.CreateAsset(ayar, yol);
        return ayar;
    }

    private static void BolumKur(BolumAyari ayar, string[] oyunlar)
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera kamera = KameraKur();
        OdaKur(ayar.no);
        NoelBaba noel = NoelKur();
        GozHareketi elfGozleri = ElfKur();
        OyunPenceresi pencere = PencereKur(out Transform icerik);
        var sekiller = new TemelSekiller { kare = kare, daire = daire, kutu = kutu, font = font };
        Gorev[] gorevler = System.Array.ConvertAll(oyunlar, oyun => GorevKurucu.Koy(oyun, icerik, sekiller));
        ArayuzKur(kamera, ayar, noel, pencere, gorevler, elfGozleri);
        SeslerKoy("MuzikOyun");
        EditorSceneManager.SaveScene(sahne, BolumYolu(ayar.no));
    }

    private static Camera KameraKur()
    {
        // Ekran 16:9 değilse kenarda kalan şeritleri bu kamera boyar.
        var serit = new GameObject("KenarKamerasi").AddComponent<Camera>();
        serit.depth = -2;
        serit.cullingMask = 0;
        serit.clearFlags = CameraClearFlags.SolidColor;
        serit.backgroundColor = Renk("#141B33");

        var kamera = new GameObject("Main Camera").AddComponent<Camera>();
        kamera.tag = "MainCamera";
        kamera.transform.position = new Vector3(0f, 0f, -10f);
        kamera.orthographic = true;
        kamera.orthographicSize = 5.4f;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Renk("#141B33");
        kamera.gameObject.AddComponent<AudioListener>();
        kamera.gameObject.AddComponent<EkranOrani>();
        return kamera;
    }

    private static Transform TuvalKur(Camera kamera)
    {
        var nesne = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var tuval = nesne.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceCamera;
        tuval.worldCamera = kamera;
        tuval.planeDistance = 5f;
        tuval.sortingOrder = 100;
        var olcek = nesne.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1920f, 1080f);
        olcek.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        return nesne.transform;
    }

    // Odanın parçaları ve yerleri Sprites/Sahne/Yerlesim<no>.json'dan okunur. Pencerelerin (3. odada garaj kapısının) dışında kar yağar.
    private static void OdaKur(int no)
    {
        var oda = new GameObject("Oda").transform;
        foreach (YerlesimSatiri satir in YerlesimSatiri.Oku(SpriteKlasoru + "Sahne/Yerlesim" + no + ".json"))
        {
            Sprite sprite = SpriteBul("Sahne/" + satir.ad);
            if (sprite == null) sprite = SpriteBul("Gorev/" + satir.ad); // kamyon
            if (sprite == null) { Debug.LogWarning("Süs resmi bulunamadı: " + satir.ad); continue; }
            float kayma = no == 1 && satir.ad == "YilbasiAgaci" ? 0.65f : 0f; // genis seridin ve elfin kulaginin arkasinda kalmasin
            BoyluResim(satir.ad, oda, sprite, satir.x + kayma, satir.y, satir.en, satir.boy, satir.sira);
            if (satir.ad == "ArkaPlan" + no)
                KarKoy(SpriteKlasoru + "Sahne/" + satir.ad + ".png", "Sahne/KarMaskesi" + no, new Vector2(satir.x, satir.y), new Vector2(satir.en, satir.boy), satir.sira);
        }
    }

    // Windows açılış ekranı (Unity logosu yerine logo + oyunun adı), .exe simgesi (elfin yüzü), şirket adı.
    // Resimleri Tasarim/acilis_simge.ps1 üretir: Sprites/Logo/AcilisEkrani.png ve Sprites/Logo/ElfSimgesi.png.
    private const string SirketAdi = "Merve Nur Yılmaz";
    private static void AcilisAyarla()
    {
        PlayerSettings.companyName = SirketAdi;
        Sprite acilis = SpriteBul("Logo/AcilisEkrani");
        PlayerSettings.SplashScreen.show = acilis != null;
        PlayerSettings.SplashScreen.showUnityLogo = false; // Unity 6'da her lisansta kapatılabiliyor
        PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
        PlayerSettings.SplashScreen.backgroundColor = Renk("#4752B4"); // bölüm seçiminin gece mavisi
        PlayerSettings.SplashScreen.overlayOpacity = 0f;
        PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Dolly;
        if (acilis != null) PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2.5f, acilis) };

        var simge = AssetDatabase.LoadAssetAtPath<Texture2D>(SpriteKlasoru + "Logo/ElfSimgesi.png");
        if (simge != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { simge }, IconKind.Any);
    }

    // "NoelBaba" nesnesinin yeri = durup baktığı yer (piksel 1440-1860). "Gorunus" sağdan kayarak gelir ve gider.
    // Resim üç kat: alt, göz bebekleri, üst. Sadece göz bebekleri kayar. Uyarıda duracağı yerin üstünde "!", pencerenin üstünde "Noel Baba geliyor!" çıkar.
    private static NoelBaba NoelKur()
    {
        var kok = new GameObject("NoelBaba");
        kok.transform.position = new Vector3(6.9f, -0.5f, 0f);

        var gorunus = new GameObject("Gorunus").transform;
        gorunus.SetParent(kok.transform, false);
        var normal = new GameObject("Normal").transform;
        normal.SetParent(gorunus, false);
        Resim("Karakter", "NoelBaba_Alt", normal, 0f, 0f, -5);
        SpriteRenderer bebekler = Resim("Karakter", "NoelBaba_Bebekler", normal, 0f, 0f, -4);
        Resim("Karakter", "NoelBaba_Ust", normal, 0f, 0f, -3);
        GameObject yiyen = Resim("Karakter", "NoelBaba_Yiyor", gorunus, 0f, 0f, -5).gameObject; // aynı boy, aynı yer
        yiyen.SetActive(false);
        GozKur(kok, bebekler.transform, 0f, 0.41f); // çizimde sola bakıyor; sağa kayabilir

        var unlem = new GameObject("Unlem");
        unlem.transform.SetParent(kok.transform, false);
        // Noel Baba'nın duracağı yerin üstünde kırmızı yuvarlak içinde "!"
        var isaret = new GameObject("Isaret").transform;
        isaret.SetParent(unlem.transform, false);
        isaret.localPosition = new Vector3(0f, 3.85f, 0f);
        Sekil("Kenar", isaret, daire, "#FFFFFF", 0f, 0f, 1.6f, 1.6f, 20);
        Sekil("Zemin", isaret, daire, "#FF3B47", 0f, 0f, 1.4f, 1.4f, 21);
        Sekil("Cizgi", isaret, kare, "#FFFFFF", 0f, 0.17f, 0.24f, 0.66f, 22);
        Sekil("Nokta", isaret, daire, "#FFFFFF", 0f, -0.4f, 0.28f, 0.28f, 22);
        // Oyuncunun baktığı yerde, oyun penceresinin üstünde yazı
        var serit = new GameObject("Serit").transform;
        serit.SetParent(unlem.transform, false);
        serit.localPosition = new Vector3(PencereYeri.x - 6.9f, 2.85f, 0f);
        var seritIci = new GameObject("Ic").transform; // ölçüler piksel
        seritIci.SetParent(serit, false);
        seritIci.localScale = Vector3.one * 0.01f;
        BalonKutusu(seritIci, "#FFFFFF", 532f, 96f, 30);
        BalonKutusu(seritIci, "#FF3B47", 516f, 80f, 31);
        DunyaYazisi("Yazi", seritIci, 50f, 0f, 0f, "#FFFFFF", 32).text = "Noel Baba geliyor!";
        unlem.SetActive(false);

        // Kurabiye yerken başının üstünde balon
        var balon = new GameObject("YemeBalonu");
        balon.transform.SetParent(kok.transform, false);
        balon.transform.localPosition = new Vector3(-0.4f, 3.55f, 0f);
        balon.transform.localScale = Vector3.one * 0.01f; // içindeki ölçüler piksel
        BalonKutusu(balon.transform, "#7A3B12", 372f, 92f, 20);
        BalonKutusu(balon.transform, "#FFFFFF", 360f, 80f, 21);
        TMP_Text yemeYazisi = DunyaYazisi("Yazi", balon.transform, 44f, 0f, 0f, "#1C7A5E", 22);
        yemeYazisi.text = "Afiyet olsun! 5";
        balon.SetActive(false);

        var noel = kok.AddComponent<NoelBaba>();
        Bagla(noel, "yemeBalonu", balon);
        Bagla(noel, "yemeYazisi", yemeYazisi);
        Bagla(noel, "normalResim", normal.gameObject);
        Bagla(noel, "yiyenResim", yiyen);
        Bagla(noel, "gorunus", gorunus);
        Bagla(noel, "unlem", unlem);
        ListeBagla(noel, "atanUyarilar", new Object[] { isaret, serit });
        SayiBagla(noel, "disariX", 5.4f); // ekranın sağ dışı
        return noel;
    }

    private static void BalonKutusu(Transform ust, string renk, float en, float boy, int sira)
    {
        SpriteRenderer zemin = Sekil("Balon", ust, kutu, renk, 0f, 0f, 1f, 1f, sira);
        zemin.drawMode = SpriteDrawMode.Sliced;
        zemin.size = new Vector2(en, boy);
    }

    // Elf tezgâhın arkasında, elleri tezgâhın önünde (o yüzden kollar ayrı parça). Gövde de üç kat: alt, göz bebekleri, üst.
    private static GozHareketi ElfKur()
    {
        var kok = new GameObject("Elf");
        kok.transform.position = new Vector3(-4.15f, -1.76f, 0f); // piksel 365-725; şerit kulağını örtmez, eller tezgâhta
        kok.transform.localScale = new Vector3(0.82f, 0.82f, 1f);
        Resim("Karakter", "Elf_Alt", kok.transform, 0f, 0f, 0);
        SpriteRenderer bebekler = Resim("Karakter", "Elf_Bebekler", kok.transform, 0f, 0f, 1);
        Resim("Karakter", "Elf_Ust", kok.transform, 0f, 0f, 2);
        Resim("Karakter", "Elf_Kollar", kok.transform, 0f, 0f, 12);
        return GozKur(kok, bebekler.transform, -0.41f, 0f); // çizimde sağa bakıyor; sola kayabilir
    }

    private static GozHareketi GozKur(GameObject kok, Transform bebekler, float enSol, float enSag)
    {
        var goz = kok.AddComponent<GozHareketi>();
        Bagla(goz, "bebekler", bebekler);
        SayiBagla(goz, "enSol", enSol);
        SayiBagla(goz, "enSag", enSag);
        return goz;
    }

    // Ortadaki sarı oyun penceresi. İçindeki ölçüler gorevler.ai ile aynı: pencere 900 x 500, ortası (0,0).
    private static OyunPenceresi PencereKur(out Transform icerik)
    {
        Transform kok = new GameObject("OyunPenceresi").transform;
        kok.position = PencereYeri;
        kok.localScale = new Vector3(PencereOlcegi, PencereOlcegi, 1f);

        List<YerlesimSatiri> yerler = YerlesimSatiri.Oku(SpriteKlasoru + "Gorev/Yerlesim.json");
        PencereParcasi(kok, yerler, "Pencere", 0f, 0f, 906f, 507f, 40, "#FFE066");
        YerlesimSatiri baslik = PencereParcasi(kok, yerler, "PencereBaslik", 0f, 285f, 545f, 100f, 88, "#FF5C7A");
        YerlesimSatiri ipucu = PencereParcasi(kok, yerler, "PencereIpucu", 0f, -312f, 905f, 106f, 88, "#FFE066");
        TMP_Text baslikYazisi = DunyaYazisi("BaslikYazisi", kok, 46f, baslik.x, baslik.y, "#FFFFFF", 89);
        TMP_Text ipucuYazisi = DunyaYazisi("IpucuYazisi", kok, 42f, ipucu.x, ipucu.y, "#8A3410", 89);

        icerik = new GameObject("Icerik").transform;
        icerik.SetParent(kok, false);

        SpriteRenderer tik = BoyluResim("BittiTiki", kok, ArayuzSprite("IkonTik"), 0f, 0f, 230f, 230f, 95);
        tik.gameObject.SetActive(false);
        YildizPatlamasi patlama = PatlamaKoy(kok, 0f, 0f, 12, 250f, 62f, 96); // tikin çevresinde, önünde
        patlama.gameObject.SetActive(false);

        var pencere = kok.gameObject.AddComponent<OyunPenceresi>();
        Bagla(pencere, "patlama", patlama);
        Bagla(pencere, "baslikYazisi", baslikYazisi);
        Bagla(pencere, "ipucuYazisi", ipucuYazisi);
        Bagla(pencere, "bittiTiki", tik.gameObject);
        kok.gameObject.SetActive(false); // bölüm pencere kapalı başlar
        return pencere;
    }

    // Pencerenin bir parçası: çizimi varsa o, yoksa düz yuvarlak köşeli kutu.
    private static YerlesimSatiri PencereParcasi(Transform ust, List<YerlesimSatiri> yerler, string ad,
        float x, float y, float en, float boy, int sira, string yedekRenk)
    {
        YerlesimSatiri yer = yerler.Find(s => s.ad == ad) ?? new YerlesimSatiri { ad = ad, x = x, y = y, en = en, boy = boy };
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + "Arayuz/" + ad + ".png");
        if (sprite != null) BoyluResim(ad, ust, sprite, yer.x, yer.y, yer.en, yer.boy, sira);
        else
        {
            SpriteRenderer resim = Sekil(ad, ust, kutu, yedekRenk, yer.x, yer.y, 1f, 1f, sira);
            resim.drawMode = SpriteDrawMode.Sliced;
            resim.size = new Vector2(yer.en, yer.boy);
        }
        return yer;
    }

    private static void ArayuzKur(Camera kamera, BolumAyari ayar, NoelBaba noel, OyunPenceresi pencere, Gorev[] gorevler, GozHareketi elfGozleri)
    {
        Transform t = TuvalKur(kamera);
        var bolum = new GameObject("BolumYoneticisi").AddComponent<BolumYoneticisi>();
        Bagla(bolum, "ayar", ayar);

        // Soldaki görev şeridi: yuvalar + altta kurabiye.
        Image serit = Gorsel("Panel", "GorevSeridi", t, SeritX, SeritY, true); // tıklamayı tutar: şeride basmak oyun hareketi sayılmaz
        serit.rectTransform.sizeDelta = new Vector2(SeritEn, SeritBoy);
        Image kurabiye = Gorsel("Kurabiye", "Kurabiye", serit.transform, -52f, -358f, true);
        var kurabiyeDugmesi = kurabiye.gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(kurabiyeDugmesi.onClick, bolum.KurabiyeVer);
        Bagla(bolum, "kurabiyeResmi", kurabiye.gameObject.AddComponent<CanvasGroup>());
        TMP_Text kurabiyeSayisi = Yazi("KurabiyeSayisi", serit.transform, "x1", 62f, 72f, -358f, 110f, 80f, TextAlignmentOptions.Center, "#FFFFFF", true);
        if (yesilKenarliYazi != null) kurabiyeSayisi.fontSharedMaterial = yesilKenarliYazi;
        Bagla(bolum, "kurabiyeSayisi", kurabiyeSayisi);

        var halka = new GameObject("SeciliHalkasi", typeof(Image));
        Yerlestir(halka, serit.transform, 0f, 0f, 152f, 152f);
        halka.GetComponent<Image>().sprite = daire;
        halka.GetComponent<Image>().color = Renk("#FFE14D");
        halka.GetComponent<Image>().raycastTarget = false;
        halka.SetActive(false);

        var yuvalar = new Object[gorevler.Length];
        var tikler = new Object[gorevler.Length];
        var yuvaDugmeleri = new Button[gorevler.Length];
        for (int i = 0; i < gorevler.Length; i++)
        {
            string oyun = gorevler[i].name;
            bool ikonVar = SpriteBul("Arayuz/Ikon" + oyun) != null;
            Image yuva = Gorsel(ikonVar ? "Ikon" + oyun : "IkonBos", "GorevYuvasi" + (i + 1), serit.transform, YuvaYerleri[i].x, YuvaYerleri[i].y, true);
            if (!ikonVar) // ikon çizimi gelene kadar oyunun adı yazar
                Yazi("Ad", yuva.transform, gorevler[i].Baslik.Replace(" ", "\n"), 25f, 0f, 0f, 126f, 80f, TextAlignmentOptions.Center, "#7A3B12", false);
            yuvaDugmeleri[i] = yuva.gameObject.AddComponent<Button>();
            GameObject tik = Gorsel("IkonTik", "Tik", yuva.transform, 0f, 0f, false).gameObject;
            tik.SetActive(false);
            yuvalar[i] = yuva.rectTransform;
            tikler[i] = tik;
        }

        // Penceredeki X: pencere dünyada, düğme arayüzde. İkisinin yeri aynı hesaptan çıkar (1 birim = 100 piksel).
        YerlesimSatiri kapatYeri = YerlesimSatiri.Oku(SpriteKlasoru + "Gorev/Yerlesim.json").Find(s => s.ad == "PencereKapat")
            ?? new YerlesimSatiri { x = 430f, y = 234f, en = 82f, boy = 82f };
        var kapat = new GameObject("PencereKapat", typeof(Image), typeof(Button));
        float piksel = PencereOlcegi * 100f;
        Yerlestir(kapat, t, PencereYeri.x * 100f + kapatYeri.x * piksel, PencereYeri.y * 100f + kapatYeri.y * piksel, kapatYeri.en * piksel, kapatYeri.boy * piksel);
        var kapatSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + "Arayuz/PencereKapat.png");
        kapat.GetComponent<Image>().sprite = kapatSprite != null ? kapatSprite : daire;
        if (kapatSprite == null)
        {
            kapat.GetComponent<Image>().color = Renk("#3DBE7B");
            Yazi("Yazi", kapat.transform, "X", 42f, 0f, 0f, 60f, 60f, TextAlignmentOptions.Center, "#FFFFFF", false);
        }
        kapat.SetActive(false);
        Bagla(pencere, "kapatDugmesi", kapat);

        // Üst sıra: Zaman (sol), çanlar = haklar (orta), Skor (sağ)
        Image zaman = Gorsel("ZamanCubugu", "ZamanCubugu", t, -765f, 469f, false);
        Yazi("Etiket", zaman.transform, "Zaman", 38f, -57f, -1f, 170f, 60f, TextAlignmentOptions.Left, "#FFFFFF", false);
        TMP_Text sure = Yazi("Sure", zaman.transform, $"{(int)ayar.sure / 60}:{(int)ayar.sure % 60:00}", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        Image skorCubugu = Gorsel("SkorCubugu", "SkorCubugu", t, 765f, 469f, false);
        Yazi("Etiket", skorCubugu.transform, "Skor", 38f, -57f, -1f, 170f, 60f, TextAlignmentOptions.Left, "#FFFFFF", false);
        TMP_Text skor = Yazi("Skor", skorCubugu.transform, "0", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        var canlar = new Object[ayar.hak];
        for (int i = 0; i < canlar.Length; i++)
            canlar[i] = Gorsel("Can", "Can" + (i + 1), t, 80f * (i - (canlar.Length - 1) / 2f), 469f, false);

        // Çanların altında beyaz kenarlı koyu yeşil kutu: arkasında ne çizili olursa olsun okunur.
        Image seriKutusu = KutuKoy("SeriYazisi", t, "#FFFFFF", 0f, 396f, 216f, 60f, 26f);
        KutuKoy("Zemin", seriKutusu.transform, "#1C7A5E", 0f, 0f, 204f, 48f, 20f);
        TMP_Text seri = Yazi("Yazi", seriKutusu.transform, "Seri x1,1", 36f, 0f, 1f, 196f, 46f, TextAlignmentOptions.Center, "#FFFFFF", false);
        seriKutusu.gameObject.SetActive(false);
        TMP_Text kazanc = Yazi("KazancYazisi", t, "+300", 84f, 90f, 130f, 500f, 110f, TextAlignmentOptions.Center, "#FFE14D", true);
        kazanc.gameObject.SetActive(false);

        TMP_Text yakalandin = Yazi("Yakalandin", t, "YAKALANDIN!", 96f, 0f, 240f, 900f, 130f, TextAlignmentOptions.Center, "#FF3B47", true);
        if (beyazKenarliYazi != null) yakalandin.fontSharedMaterial = beyazKenarliYazi;
        yakalandin.gameObject.SetActive(false);

        // Pencerenin açılacağı yerde, oyun ipucuyla aynı sarı kutuda durur; ilk oyun açılınca kaybolur.
        Image sec = ResimKoy("Arayuz/PencereIpucu", t, 90f, -60f, 704f);
        sec.name = "SecYazisi";
        Yazi("Yazi", sec.transform, "Soldan bir oyuncak seç!", 44f, 0f, 1f, 680f, 76f, TextAlignmentOptions.Center, "#8A3410", false);

        // Duraklatma paneli düğmelerden ÖNCE kurulur ki sağ üstteki düğmeler üstünde kalsın ve tıklanabilsin.
        Bagla(bolum, "duraklatmaPaneli", DuraklatmaKur(t, bolum, ayar));

        // Skor'un altında, en sağda alt alta; Noel Baba'nın yüzünü kapatmaz.
        Image durdur = Gorsel("DugmeDurdur", "DugmeDurdur", t, 888f, 378f, true);
        durdur.gameObject.AddComponent<Button>();
        SesDugmesiKoy(t, 888f, 296f);

        // Sona kurulan önde görünür.
        Bagla(bolum, "sonucEkrani", SonucKur(t));
        if (ayar.no == Akis.BolumSayisi) Bagla(bolum, "sonAnimasyonu", SonAnimasyonuKur(t)); // bütün ekranı örter; bitince kapanır, sonra sonuç açılır
        Bagla(bolum, "hikayePaneli", HikayeKur(t, ayar));
        Bagla(bolum, "rozetBildirimi", BildirimKur(t));

        Bagla(bolum, "noelBaba", noel);
        Bagla(bolum, "pencere", pencere);
        ListeBagla(bolum, "gorevler", gorevler);
        Bagla(bolum, "elfGozleri", elfGozleri);
        Bagla(bolum, "noelGozleri", noel.GetComponent<GozHareketi>());
        ListeBagla(bolum, "gorevYuvalari", yuvalar);
        ListeBagla(bolum, "yuvaTikleri", tikler);
        Bagla(bolum, "seciliHalkasi", halka.transform);
        for (int i = 0; i < yuvaDugmeleri.Length; i++)
            UnityEventTools.AddIntPersistentListener(yuvaDugmeleri[i].onClick, bolum.GorevAc, i);
        UnityEventTools.AddPersistentListener(kapat.GetComponent<Button>().onClick, bolum.PencereyiKapat);
        Bagla(bolum, "sureYazisi", sure);
        Bagla(bolum, "skorYazisi", skor);
        Bagla(bolum, "seriKutusu", seriKutusu.gameObject);
        Bagla(bolum, "seriYazisi", seri);
        Bagla(bolum, "kazancYazisi", kazanc);
        ListeBagla(bolum, "canlar", canlar);
        Bagla(bolum, "canDolu", ArayuzSprite("Can"));
        Bagla(bolum, "canSoluk", ArayuzSprite("CanSoluk"));
        Bagla(bolum, "yakalandinYazisi", yakalandin);
        Bagla(bolum, "secYazisi", sec.gameObject);
        UnityEventTools.AddPersistentListener(durdur.GetComponent<Button>().onClick, bolum.DuraklatDegistir);
    }
}
