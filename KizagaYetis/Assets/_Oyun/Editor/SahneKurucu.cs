using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bolum1 ve geçici Deneme sahnesini çizimlerle kurar. Sadece editörde çalışır, oyunun içine girmez.
// DİKKAT: Yeniden çalıştırınca bu sahnelerin üstüne yazar; sahnede elle yapılan değişiklik kaybolur.
// Oyunların zorluk sayıları prefab'larda durur (Prefabs/Gorev), onlar kaybolmaz.
// Konumlar Unity birimiyle: ekran 19,2 x 10,8 birim, orta nokta (0,0). Arayüz 1920 x 1080 piksel, orta nokta (0,0).
public static class SahneKurucu
{
    private const string SpriteKlasoru = "Assets/_Oyun/Sprites/";
    private const string FontKlasoru = "Assets/_Oyun/Fonts/";
    public const string Bolum1Yolu = "Assets/_Oyun/Scenes/Bolum1.unity";
    public const string DenemeYolu = "Assets/_Oyun/Scenes/Deneme.unity";

    // Görev şeridi: Zaman kutusuyla aynı genişlikte, ekranın altına kadar (piksel x 27-363, y 130-1055).
    private const float SeritX = -765f, SeritY = -52f, SeritEn = 339f, SeritBoy = 928f;
    // Yuvalar çapraz dizilir: sol, sağ, sol, sağ, orta. Konumlar şeridin ortasına göre.
    private static readonly Vector2[] YuvaYerleri =
        { new Vector2(-75f, 356f), new Vector2(75f, 224f), new Vector2(-75f, 92f), new Vector2(75f, -40f), new Vector2(0f, -172f) };
    private static readonly Vector2 PencereYeri = new Vector2(0.9f, -1.72f); // sarı alanın ortası: piksel 1050, 712
    private const float PencereOlcegi = 7f / 900f; // çizimde 900 olan en, ekranda 700 piksel

    private static readonly string[] Bolum1Oyunlari = { "Dikme", "Boyama", "Pamuk", "Kurma", "Tren" };
    private static readonly string[] DenemeOyunlari = { "Paketleme", "Ksilofon", "RobotPili", "KizakParlatma" };

    private static Sprite kare;
    private static Sprite daire;
    private static Sprite kutu;
    private static TMP_FontAsset font;
    private static Material kenarliYazi;
    private static Material beyazKenarliYazi; // "YAKALANDIN!"
    private static Material yesilKenarliYazi; // kurabiyenin yanındaki "x1"

    [MenuItem("Kizaga Yetis/Sahneleri yeniden kur")]
    public static void Kur()
    {
        Directory.CreateDirectory("Assets/_Oyun/Scenes");
        kare = SpriteUret("Kare", (x, y) => 1f, 0);
        daire = SpriteUret("Daire", (x, y) => Mathf.Clamp01(128f - Vector2.Distance(new Vector2(x, y), Vector2.one * 128f)), 0);
        kutu = SpriteUret("Kutu", (x, y) => Mathf.Clamp01(KoseYaricapi + 0.5f - KoseUzakligi(x, y)), KoseYaricapi);
        FontHazirla();

        SahneKur(DenemeYolu, DenemeOyunlari, 600f);
        SahneKur(Bolum1Yolu, Bolum1Oyunlari, 120f); // sonda: editörde açık kalan sahne bu olsun
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Bolum1Yolu, true) }; // Deneme build'e girmez

        PlayerSettings.productName = "Kizaga Yetis";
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

    // Geçici deneme menüsü: 2. ve 3. bölüm gelince Deneme sahnesiyle birlikte silinecek.
    [MenuItem("Kizaga Yetis/Deneme/Bolum 1'i oyna")]
    private static void Bolum1Oyna() => Oyna(Bolum1Yolu);

    [MenuItem("Kizaga Yetis/Deneme/Diger 4 oyunu oyna")]
    private static void DenemeOyna() => Oyna(DenemeYolu);

    [MenuItem("Kizaga Yetis/Deneme/Bolum 1'i oyna", true)]
    [MenuItem("Kizaga Yetis/Deneme/Diger 4 oyunu oyna", true)]
    private static bool OynanabilirMi() => !EditorApplication.isPlayingOrWillChangePlaymode;

    private static void Oyna(string yol)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(yol);
        EditorApplication.EnterPlaymode();
    }

    private static void SahneKur(string yol, string[] oyunlar, float sure)
    {
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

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

        OdaKur();
        NoelBaba noel = NoelKur();
        GozHareketi elfGozleri = ElfKur();
        OyunPenceresi pencere = PencereKur(out Transform icerik);
        var sekiller = new TemelSekiller { kare = kare, daire = daire, kutu = kutu, font = font };
        Gorev[] gorevler = System.Array.ConvertAll(oyunlar, oyun => GorevKurucu.Koy(oyun, icerik, sekiller));
        ArayuzKur(kamera, noel, pencere, oyunlar, gorevler, elfGozleri, sure);

        EditorSceneManager.SaveScene(sahne, yol);
    }

    // Geniş oda çizimi geldiyse yerleri Sprites/Sahne/Yerlesim1.json'dan okunur. Gelmediyse eski kare oda yanlara aynalanır.
    private static void OdaKur()
    {
        var oda = new GameObject("Oda").transform;
        bool yerlesimVar = false;
        foreach (YerlesimSatiri satir in YerlesimSatiri.Oku(SpriteKlasoru + "Sahne/Yerlesim1.json"))
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + "Sahne/" + satir.ad + ".png");
            if (sprite == null) sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + "Gorev/" + satir.ad + ".png"); // kamyon
            if (sprite == null) { Debug.LogWarning("Süs resmi bulunamadı: " + satir.ad); continue; }
            float kayma = satir.ad == "YilbasiAgaci" ? 0.65f : 0f; // genis seridin ve elfin kulaginin arkasinda kalmasin
            BoyluResim(satir.ad, oda, sprite, satir.x + kayma, satir.y, satir.en, satir.boy, satir.sira);
            yerlesimVar = true;
        }
        if (yerlesimVar) return;

        foreach (int yan in new[] { -1, 0, 1 })
        {
            float yon = yan == 0 ? 1f : -1f;
            Resim("Sahne", "ArkaPlan", oda, 10.8f * yan, 0f, -20).transform.localScale = new Vector3(yon, 1f, 1f);
            Resim("Sahne", "Tezgah", oda, 10.8f * yan, -4.374f, 10).transform.localScale = new Vector3(yon, 1f, 1f);
        }
        Resim("Sahne", "Dolap", oda, 3.0f, -0.491f, -18);
        Resim("Sahne", "Ayicik1", oda, 0.28f, 1.879f, -17);
        Resim("Sahne", "Ayicik2", oda, 1.38f, 1.647f, -17);
        Resim("Sahne", "Ayicik3", oda, 2.26f, 1.496f, -17);
        Resim("Sahne", "YilbasiAgaci", oda, -2.0f, 1.291f, -16);
        Resim("Gorev", "Kamyon", oda, -8.0f, -2.93f, 14); // sadece süs
        Resim("Gorev", "Tekerlek", oda, -8.98f, -3.22f, 15);
    }

    // "NoelBaba" nesnesinin yeri = durup baktığı yer (piksel 1440-1860). "Gorunus" sağdan kayarak gelir ve gider.
    // Resim üç kat: alt, göz bebekleri, üst. Sadece göz bebekleri kayar. Uyarıda duracağı yerin üstünde "!" çıkar.
    private static NoelBaba NoelKur()
    {
        var kok = new GameObject("NoelBaba");
        kok.transform.position = new Vector3(6.9f, -0.5f, 0f);

        var gorunus = new GameObject("Gorunus").transform;
        gorunus.SetParent(kok.transform, false);
        Resim("Karakter", "NoelBaba_Alt", gorunus, 0f, 0f, -5);
        SpriteRenderer bebekler = Resim("Karakter", "NoelBaba_Bebekler", gorunus, 0f, 0f, -4);
        Resim("Karakter", "NoelBaba_Ust", gorunus, 0f, 0f, -3);
        GozKur(kok, bebekler.transform, 0f, 0.41f); // çizimde sola bakıyor; sağa kayabilir

        var unlem = new GameObject("Unlem");
        unlem.transform.SetParent(kok.transform, false);
        Sekil("CizgiKenar", unlem.transform, kare, "#7A3B12", 0f, 4.0f, 0.46f, 1.16f, 20);
        Sekil("NoktaKenar", unlem.transform, daire, "#7A3B12", 0f, 3.1f, 0.5f, 0.5f, 20);
        Sekil("Cizgi", unlem.transform, kare, "#FFD24A", 0f, 4.0f, 0.3f, 1f, 21);
        Sekil("Nokta", unlem.transform, daire, "#FFD24A", 0f, 3.1f, 0.34f, 0.34f, 21);
        unlem.SetActive(false);

        var noel = kok.AddComponent<NoelBaba>();
        Bagla(noel, "gorunus", gorunus);
        Bagla(noel, "unlem", unlem);
        SayiBagla(noel, "disariX", 5.4f); // ekranın sağ dışı
        return noel;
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

        var pencere = kok.gameObject.AddComponent<OyunPenceresi>();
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

    private static void ArayuzKur(Camera kamera, NoelBaba noel, OyunPenceresi pencere, string[] oyunlar, Gorev[] gorevler,
        GozHareketi elfGozleri, float bolumSuresi)
    {
        var tuvalNesnesi = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var tuval = tuvalNesnesi.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceCamera;
        tuval.worldCamera = kamera;
        tuval.planeDistance = 5f;
        tuval.sortingOrder = 100;
        var olcek = tuvalNesnesi.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1920f, 1080f);
        olcek.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Transform t = tuvalNesnesi.transform;

        // Soldaki görev şeridi: yuvalar + altta kurabiye.
        Image serit = Gorsel("Panel", "GorevSeridi", t, SeritX, SeritY, true); // tıklamayı tutar: şeride basmak oyun hareketi sayılmaz
        serit.rectTransform.sizeDelta = new Vector2(SeritEn, SeritBoy);
        Gorsel("Kurabiye", "Kurabiye", serit.transform, -52f, -358f, false); // şimdilik sadece resim (Paket 2)
        TMP_Text kurabiyeSayisi = Yazi("KurabiyeSayisi", serit.transform, "x1", 62f, 72f, -358f, 110f, 80f, TextAlignmentOptions.Center, "#FFFFFF", true);
        if (yesilKenarliYazi != null) kurabiyeSayisi.fontSharedMaterial = yesilKenarliYazi;

        var halka = new GameObject("SeciliHalkasi", typeof(Image));
        Yerlestir(halka, serit.transform, 0f, 0f, 152f, 152f);
        halka.GetComponent<Image>().sprite = daire;
        halka.GetComponent<Image>().color = Renk("#FFE14D");
        halka.GetComponent<Image>().raycastTarget = false;
        halka.SetActive(false);

        var yuvalar = new Object[oyunlar.Length];
        var tikler = new Object[oyunlar.Length];
        var yuvaDugmeleri = new Button[oyunlar.Length];
        for (int i = 0; i < oyunlar.Length; i++)
        {
            bool ikonVar = File.Exists(SpriteKlasoru + "Arayuz/Ikon" + oyunlar[i] + ".png");
            Image yuva = Gorsel(ikonVar ? "Ikon" + oyunlar[i] : "IkonBos", "GorevYuvasi" + (i + 1), serit.transform, YuvaYerleri[i].x, YuvaYerleri[i].y, true);
            if (!ikonVar) // ikon çizimi gelene kadar oyunun adı yazar
                Yazi("Ad", yuva.transform, GorevKurucu.KisaAd(oyunlar[i]).Replace(" ", "\n"), 25f, 0f, 0f, 126f, 80f, TextAlignmentOptions.Center, "#7A3B12", false);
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
        TMP_Text sure = Yazi("Sure", zaman.transform, "2:00", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        Image skorCubugu = Gorsel("SkorCubugu", "SkorCubugu", t, 765f, 469f, false);
        Yazi("Etiket", skorCubugu.transform, "Skor", 38f, -57f, -1f, 170f, 60f, TextAlignmentOptions.Left, "#FFFFFF", false);
        TMP_Text skor = Yazi("Skor", skorCubugu.transform, "0", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        var canlar = new Object[]
        {
            Gorsel("Can", "Can1", t, -40f, 469f, false),
            Gorsel("Can", "Can2", t, 40f, 469f, false),
        };

        TMP_Text yakalandin = Yazi("Yakalandin", t, "YAKALANDIN!", 96f, 0f, 240f, 900f, 130f, TextAlignmentOptions.Center, "#FF3B47", true);
        if (beyazKenarliYazi != null) yakalandin.fontSharedMaterial = beyazKenarliYazi;
        yakalandin.gameObject.SetActive(false);

        // Pencerenin açılacağı yerde durur; ilk oyun açılınca kaybolur.
        TMP_Text sec = Yazi("SecYazisi", t, "Soldan bir oyuncak seç!", 56f, 90f, -60f, 700f, 90f, TextAlignmentOptions.Center, "#FFFFFF", true);

        // Duraklatma perdesi düğmelerden ÖNCE kurulur ki düğmeler üstünde kalsın ve tıklanabilsin.
        var perde = new GameObject("DuraklatmaPaneli", typeof(Image));
        var perdeRt = (RectTransform)perde.transform;
        perdeRt.SetParent(t, false);
        perdeRt.anchorMin = Vector2.zero;
        perdeRt.anchorMax = Vector2.one;
        perdeRt.sizeDelta = Vector2.zero;
        perde.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.2f, 0.65f);
        perde.GetComponent<Image>().raycastTarget = false;
        Yazi("Yazi", perde.transform, "Duraklatıldı", 90f, 0f, 40f, 900f, 130f, TextAlignmentOptions.Center, "#FFFFFF", true);
        Yazi("Ipucu", perde.transform, "Devam etmek için düğmeye tekrar bas", 36f, 0f, -50f, 900f, 60f, TextAlignmentOptions.Center, "#FFFFFF", false);
        perde.SetActive(false);

        // Skor'un altında, en sağda alt alta; Noel Baba'nın yüzünü kapatmaz.
        Image durdur = Gorsel("DugmeDurdur", "DugmeDurdur", t, 888f, 378f, true);
        durdur.gameObject.AddComponent<Button>();
        Image sesResmi = Gorsel("DugmeSes", "DugmeSes", t, 888f, 296f, true);
        sesResmi.gameObject.AddComponent<Button>();
        var ses = sesResmi.gameObject.AddComponent<SesDugmesi>();
        Bagla(ses, "simge", sesResmi);

        // Sonuç paneli (gerçek ekranı Paket 2'de; şimdilik düz şekil)
        var panel = new GameObject("SonucPaneli", typeof(Image));
        Yerlestir(panel, t, 0f, 0f, 760f, 460f);
        panel.GetComponent<Image>().color = Renk("#2B3A67");
        TMP_Text sonuc = Yazi("SonucYazisi", panel.transform, "", 56f, 0f, 90f, 700f, 200f, TextAlignmentOptions.Center, "#FFFFFF", false);

        var dugme = new GameObject("YenidenDugmesi", typeof(Image), typeof(Button));
        Yerlestir(dugme, panel.transform, 0f, -120f, 420f, 110f);
        dugme.GetComponent<Image>().color = Renk("#3FA873");
        Yazi("Yazi", dugme.transform, "Yeniden oyna", 46f, 0f, 0f, 400f, 100f, TextAlignmentOptions.Center, "#FFFFFF", false);
        panel.SetActive(false);

        var bolum = new GameObject("BolumYoneticisi").AddComponent<BolumYoneticisi>();
        SayiBagla(bolum, "bolumSuresi", bolumSuresi);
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
        ListeBagla(bolum, "canlar", canlar);
        Bagla(bolum, "canDolu", ArayuzSprite("Can"));
        Bagla(bolum, "canSoluk", ArayuzSprite("CanSoluk"));
        Bagla(bolum, "yakalandinYazisi", yakalandin);
        Bagla(bolum, "secYazisi", sec.gameObject);
        Bagla(bolum, "duraklatmaPaneli", perde);
        Bagla(bolum, "sonucPaneli", panel);
        Bagla(bolum, "sonucYazisi", sonuc);
        UnityEventTools.AddPersistentListener(durdur.GetComponent<Button>().onClick, bolum.DuraklatDegistir);
        UnityEventTools.AddPersistentListener(sesResmi.GetComponent<Button>().onClick, ses.Degistir);
        UnityEventTools.AddPersistentListener(dugme.GetComponent<Button>().onClick, bolum.YenidenBasla);
    }
    // --- Yardımcılar ---

    // Çizim klasöründen bir resmi sahneye koyar.
    private static SpriteRenderer Resim(string klasor, string ad, Transform ust, float x, float y, int sira, float olcek = 1f)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + klasor + "/" + ad + ".png");
        if (sprite == null) Debug.LogError("Resim bulunamadı: " + klasor + "/" + ad);
        var sr = new GameObject(ad).AddComponent<SpriteRenderer>();
        sr.transform.SetParent(ust, false);
        sr.transform.localPosition = new Vector3(x, y, 0f);
        sr.transform.localScale = new Vector3(olcek, olcek, 1f);
        sr.sprite = sprite;
        sr.sortingOrder = sira;
        return sr;
    }

    // Resmi verilen en ve boya getirir (piksel sayısından bağımsız).
    private static SpriteRenderer BoyluResim(string ad, Transform ust, Sprite sprite, float x, float y, float en, float boy, int sira)
    {
        Vector2 asil = sprite.bounds.size;
        return Sekil(ad, ust, sprite, "#FFFFFF", x, y, en / asil.x, boy / asil.y, sira);
    }

    private static TMP_Text DunyaYazisi(string ad, Transform ust, float punto, float x, float y, string renk, int sira)
    {
        var yazi = new GameObject(ad).AddComponent<TextMeshPro>();
        yazi.transform.SetParent(ust, false);
        yazi.transform.localPosition = new Vector3(x, y, 0f);
        yazi.rectTransform.sizeDelta = new Vector2(860f, 100f);
        yazi.font = font;
        yazi.fontStyle = FontStyles.Bold;
        yazi.fontSize = punto * 10f; // TextMeshPro'da 10 punto = 1 birim
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.textWrappingMode = TextWrappingModes.NoWrap;
        yazi.color = Renk(renk);
        yazi.sortingOrder = sira;
        return yazi;
    }

    private static Sprite ArayuzSprite(string ad)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + "Arayuz/" + ad + ".png");
        if (sprite == null) Debug.LogError("Arayüz resmi bulunamadı: " + ad);
        return sprite;
    }

    // Arayüz resmi. Çizimler 2 kat çözünürlükte olduğu için boyut pikselin yarısıdır.
    private static Image Gorsel(string ad, string nesneAdi, Transform ust, float x, float y, bool tiklanir)
    {
        Sprite sprite = ArayuzSprite(ad);
        var nesne = new GameObject(nesneAdi, typeof(Image));
        Yerlestir(nesne, ust, x, y, sprite.rect.width / 2f, sprite.rect.height / 2f);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = sprite;
        resim.raycastTarget = tiklanir; // tıklanmayan resim fareyi tutmasın
        return resim;
    }

    private static SpriteRenderer Sekil(string ad, Transform ust, Sprite sprite, string renk,
        float x, float y, float en, float boy, int sira)
    {
        var sr = new GameObject(ad).AddComponent<SpriteRenderer>();
        sr.transform.SetParent(ust, false);
        sr.transform.localPosition = new Vector3(x, y, 0f);
        sr.transform.localScale = new Vector3(en, boy, 1f);
        sr.sprite = sprite;
        sr.color = Renk(renk);
        sr.sortingOrder = sira;
        return sr;
    }

    private static TMP_Text Yazi(string ad, Transform ust, string metin, float punto, float x, float y, float en, float boy,
        TextAlignmentOptions hiza, string renk, bool kenarli)
    {
        var nesne = new GameObject(ad, typeof(TextMeshProUGUI));
        Yerlestir(nesne, ust, x, y, en, boy);
        var yazi = nesne.GetComponent<TextMeshProUGUI>();
        yazi.font = font;
        if (kenarli && kenarliYazi != null) yazi.fontSharedMaterial = kenarliYazi;
        yazi.fontStyle = FontStyles.Bold;
        yazi.text = metin;
        yazi.fontSize = punto;
        yazi.alignment = hiza;
        yazi.textWrappingMode = TextWrappingModes.NoWrap;
        yazi.color = Renk(renk);
        yazi.raycastTarget = false;
        return yazi;
    }

    private static void Yerlestir(GameObject nesne, Transform ust, float x, float y, float en, float boy)
    {
        var rt = (RectTransform)nesne.transform;
        rt.SetParent(ust, false);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(en, boy);
    }

    // Fredoka'dan TextMeshPro fontu ve koyu kenarlı yazı malzemesi üretir (bir kez).
    private static void FontHazirla()
    {
        string fontYolu = FontKlasoru + "FredokaSDF.asset";
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontYolu);
        if (font == null)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<Font>(FontKlasoru + "Fredoka-Regular.ttf");
            if (kaynak == null)
            {
                Debug.LogWarning("Fredoka-Regular.ttf bulunamadı; TextMeshPro'nun varsayılan fontu kullanılıyor.");
                font = TMP_Settings.defaultFontAsset;
                kenarliYazi = beyazKenarliYazi = yesilKenarliYazi = null;
                return;
            }
            font = TMP_FontAsset.CreateFontAsset(kaynak);
            AssetDatabase.CreateAsset(font, fontYolu);
            font.material.name = "FredokaSDF Malzeme";
            font.atlasTexture.name = "FredokaSDF Atlas";
            AssetDatabase.AddObjectToAsset(font.material, font);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.SaveAssets();
        }

        kenarliYazi = KenarliMalzeme("FredokaKenarli", "#7A3B12", 0.1f, 0.22f);
        beyazKenarliYazi = KenarliMalzeme("FredokaBeyazKenarli", "#FFFFFF", 0.35f, 0.45f); // fontun izin verdiği en kalın kenar
        yesilKenarliYazi = KenarliMalzeme("FredokaYesilKenarli", "#1C7A5E", 0.25f, 0.35f);
    }

    private static Material KenarliMalzeme(string ad, string renk, float dolgunluk, float kalinlik)
    {
        string yol = FontKlasoru + ad + ".mat";
        var malzeme = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (malzeme != null) return malzeme;
        malzeme = new Material(font.material);
        malzeme.SetFloat(ShaderUtilities.ID_FaceDilate, dolgunluk);
        malzeme.SetFloat(ShaderUtilities.ID_OutlineWidth, kalinlik);
        malzeme.SetColor(ShaderUtilities.ID_OutlineColor, Renk(renk));
        malzeme.EnableKeyword("OUTLINE_ON");
        AssetDatabase.CreateAsset(malzeme, yol);
        return malzeme;
    }

    private static Color Renk(string kod)
    {
        ColorUtility.TryParseHtmlString(kod, out Color renk);
        return renk;
    }

    private static void Bagla(Object hedef, string alan, Object deger)
    {
        var so = new SerializedObject(hedef);
        so.FindProperty(alan).objectReferenceValue = deger;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SayiBagla(Object hedef, string alan, float deger)
    {
        var so = new SerializedObject(hedef);
        so.FindProperty(alan).floatValue = deger;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ListeBagla(Object hedef, string alan, Object[] degerler)
    {
        var so = new SerializedObject(hedef);
        SerializedProperty liste = so.FindProperty(alan);
        liste.arraySize = degerler.Length;
        for (int i = 0; i < degerler.Length; i++)
            liste.GetArrayElementAtIndex(i).objectReferenceValue = degerler[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private const int KoseYaricapi = 40;

    // Yuvarlak köşeli kutu için: noktanın, köşe dairelerinin merkezlerinin oluşturduğu iç dikdörtgene uzaklığı.
    private static float KoseUzakligi(float x, float y)
    {
        float dx = Mathf.Max(0f, Mathf.Abs(x - 128f) - (128f - KoseYaricapi));
        float dy = Mathf.Max(0f, Mathf.Abs(y - 128f) - (128f - KoseYaricapi));
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    // Beyaz temel şekil (kare, daire, kutu) üretir; zaten varsa dokunmaz. kenar > 0 ise köşeleri bozulmadan uzatılabilir.
    private static Sprite SpriteUret(string ad, System.Func<float, float, float> saydamlik, int kenar)
    {
        const int n = 256;
        string yol = SpriteKlasoru + ad + ".png";
        if (File.Exists(yol)) return AssetDatabase.LoadAssetAtPath<Sprite>(yol);

        var doku = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, saydamlik(x + 0.5f, y + 0.5f)));
        File.WriteAllBytes(yol, doku.EncodeToPNG());
        Object.DestroyImmediate(doku);

        AssetDatabase.ImportAsset(yol);
        var ayar = (TextureImporter)AssetImporter.GetAtPath(yol);
        ayar.textureType = TextureImporterType.Sprite;
        ayar.spriteImportMode = SpriteImportMode.Single;
        ayar.spritePixelsPerUnit = kenar > 0 ? 1f : n; // kare ve daire 1 birim; kutuda 1 piksel = 1 birim (pencere ölçüsü)
        ayar.spriteBorder = Vector4.one * kenar;
        ayar.mipmapEnabled = false;
        var ayrinti = new TextureImporterSettings();
        ayar.ReadTextureSettings(ayrinti);
        ayrinti.spriteMeshType = SpriteMeshType.FullRect;
        ayar.SetTextureSettings(ayrinti);
        ayar.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }
}
