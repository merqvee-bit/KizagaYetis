using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bolum1 sahnesini çizimlerle kurar. Sadece editörde çalışır, oyunun içine girmez.
// DİKKAT: Yeniden çalıştırınca Bolum1 sahnesinin üstüne yazar; sahnede elle yapılan değişiklik kaybolur.
// Konumlar Unity birimiyle: ekran 10,8 x 10,8 birim, orta nokta (0,0). Arayüz 1080 x 1080 piksel, orta nokta (0,0).
public static class SahneKurucu
{
    private const string SpriteKlasoru = "Assets/_Oyun/Sprites/";
    private const string FontKlasoru = "Assets/_Oyun/Fonts/";
    private const string SahneYolu = "Assets/_Oyun/Scenes/Bolum1.unity";

    private const float KamyonOlcegi = 1.4f; // çizim küçük; tekerlek fareyle rahat tutulsun (elf ile sağ şerit arasına sığacak kadar)
    private const float PanelOlcegi = 0.66f; // sağdaki görev şeridi çizimde ekrandan uzun
    private const float CizimBirimi = 0.0108f; // Illustrator'daki 1 birim kaç Unity birimi

    private static Sprite kare;
    private static Sprite daire;
    private static TMP_FontAsset font;
    private static Material kenarliYazi;

    [MenuItem("Kizaga Yetis/Bolum 1 sahnesini kur")]
    public static void Kur()
    {
        Directory.CreateDirectory(SpriteKlasoru);
        Directory.CreateDirectory("Assets/_Oyun/Scenes");
        kare = SpriteUret("Kare", false);
        daire = SpriteUret("Daire", true);
        FontHazirla();

        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var kamera = new GameObject("Main Camera").AddComponent<Camera>();
        kamera.tag = "MainCamera";
        kamera.transform.position = new Vector3(0f, 0f, -10f);
        kamera.orthographic = true;
        kamera.orthographicSize = 5.4f;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Renk("#141B33");
        kamera.gameObject.AddComponent<AudioListener>();

        // Oda (konumlar Sprites/Yerlesim.json dosyasından)
        var oda = new GameObject("Oda").transform;
        Resim("Sahne", "ArkaPlan", oda, 0f, 0f, -20);
        Resim("Sahne", "Dolap", oda, 2.014f, -0.491f, -18);
        Resim("Sahne", "Ayicik1", oda, -0.724f, 1.879f, -17);
        Resim("Sahne", "Ayicik2", oda, 0.383f, 1.647f, -17);
        Resim("Sahne", "Ayicik3", oda, 1.258f, 1.496f, -17);
        Resim("Sahne", "YilbasiAgaci", oda, -3.564f, 1.291f, -16);
        Resim("Sahne", "Tezgah", oda, 0f, -4.374f, 10);

        NoelBaba noel = NoelKur();
        SpriteRenderer[] elf = ElfKur();
        // Şeritteki 5 yuvanın görevleri. Kodu yazılmamış olanın yeri boş kalır, yuvası soluk görünür.
        var gorevler = new Gorev[] { GorevKur(), null, null, null, null };
        ArayuzKur(kamera, noel, gorevler, elf);

        EditorSceneManager.SaveScene(sahne, SahneYolu);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SahneYolu, true) };

        PlayerSettings.productName = "Kizaga Yetis";
        PlayerSettings.defaultScreenWidth = 900;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.defaultWebScreenWidth = 900;
        PlayerSettings.defaultWebScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        AssetDatabase.SaveAssets();
        Debug.Log("SAHNE_KURULDU");
    }

    // "NoelBaba" nesnesinin yeri = durup baktığı yer. "Gorunus" sağdan yürüyerek gelir ve gider.
    // Resim üç kat: alt, göz bebekleri, üst. Sadece göz bebekleri kayar. Uyarıda duracağı yerin üstünde "!" çıkar.
    private static NoelBaba NoelKur()
    {
        var kok = new GameObject("NoelBaba");
        kok.transform.position = new Vector3(1.1f, -0.5f, 0f);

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

        var noel = kok.AddComponent<NoelBaba>();
        Bagla(noel, "gorunus", gorunus);
        Bagla(noel, "unlem", unlem);
        return noel;
    }

    // Elf tezgâhın arkasında, elleri tezgâhın önünde (o yüzden kollar ayrı parça). Gövde de üç kat: alt, göz bebekleri, üst.
    private static SpriteRenderer[] ElfKur()
    {
        var kok = new GameObject("Elf");
        kok.transform.position = new Vector3(-3.1f, -1.34f, 0f);
        SpriteRenderer alt = Resim("Karakter", "Elf_Alt", kok.transform, 0f, 0f, 0);
        SpriteRenderer bebekler = Resim("Karakter", "Elf_Bebekler", kok.transform, 0f, 0f, 1);
        SpriteRenderer ust = Resim("Karakter", "Elf_Ust", kok.transform, 0f, 0f, 2);
        SpriteRenderer kollar = Resim("Karakter", "Elf_Kollar", kok.transform, 0f, 0f, 12);
        GozKur(kok, bebekler.transform, -0.41f, 0f); // çizimde sağa bakıyor; sola kayabilir
        return new[] { alt, bebekler, ust, kollar };
    }

    private static void GozKur(GameObject kok, Transform bebekler, float enSol, float enSag)
    {
        var goz = kok.AddComponent<GozHareketi>();
        Bagla(goz, "bebekler", bebekler);
        SayiBagla(goz, "enSol", enSol);
        SayiBagla(goz, "enSag", enSag);
    }

    private static TekerlekGorevi GorevKur()
    {
        var kok = new GameObject("TekerlekGorevi");
        const float kamyonX = 1.15f, kamyonY = -2.76f;
        Resim("Gorev", "Kamyon", kok.transform, kamyonX, kamyonY, 14, KamyonOlcegi);

        // Yuvaların kamyon ortasına göre yeri (çizimdeki ölçüler): ön, orta, arka.
        float birim = CizimBirimi * KamyonOlcegi;
        float[] yuvaKayma = { -91f, -10f, 85.5f };
        float yuvaY = kamyonY - 27f * birim;
        float[] yerX = { -4.0f, -2.6f, -1.2f }; // tekerleklerin başta durduğu yer: tezgâhın önü

        var yuvalar = new Object[yuvaKayma.Length];
        var tekerlekler = new Object[yuvaKayma.Length];
        for (int i = 0; i < yuvaKayma.Length; i++)
        {
            var yuva = new GameObject("Yuva" + (i + 1)).transform;
            yuva.SetParent(kok.transform, false);
            yuva.localPosition = new Vector3(kamyonX + yuvaKayma[i] * birim, yuvaY, 0f);
            if (i == 0) Sekil("YuvaResmi", yuva, daire, "#4B3470", 0f, 0f, 0.59f * KamyonOlcegi, 0.59f * KamyonOlcegi, 15); // çizimde ön yuva yok
            yuvalar[i] = yuva;
            tekerlekler[i] = TekerlekKur(i + 1, kok.transform, yerX[i], -4.6f);
        }

        var gorev = kok.AddComponent<TekerlekGorevi>();
        ListeBagla(gorev, "yuvalar", yuvalar);
        ListeBagla(gorev, "tekerlekler", tekerlekler);
        return gorev;
    }

    private static Tekerlek TekerlekKur(int no, Transform ust, float x, float y)
    {
        var kok = new GameObject("Tekerlek" + no);
        kok.transform.SetParent(ust, false);
        kok.transform.localPosition = new Vector3(x, y, 0f);

        SpriteRenderer resim = Resim("Gorev", "Tekerlek", kok.transform, 0f, 0f, 16, KamyonOlcegi);
        resim.name = "Resim";

        SpriteRenderer cubuk = Sekil("Cubuk", kok.transform, kare, "#3A2A3A", 0f, -0.8f, 1.2f, 0.22f, 18);
        var dolgu = new GameObject("Dolgu").transform; // sol kenardan büyür
        dolgu.SetParent(cubuk.transform, false);
        dolgu.localPosition = new Vector3(-0.5f, 0f, 0f);
        Sekil("DolguResmi", dolgu, kare, "#59D99A", 0.5f, 0f, 1f, 1f, 19);

        GameObject isaret = Resim("Arayuz", "IkonTik", kok.transform, 0.35f, 0.35f, 19, 0.45f).gameObject;
        isaret.name = "BittiIsareti";

        var tekerlek = kok.AddComponent<Tekerlek>();
        Bagla(tekerlek, "resim", resim);
        Bagla(tekerlek, "dolguCubugu", dolgu);
        Bagla(tekerlek, "bittiIsareti", isaret);
        return tekerlek;
    }

    private static void ArayuzKur(Camera kamera, NoelBaba noel, Gorev[] gorevler, SpriteRenderer[] elf)
    {
        var tuvalNesnesi = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var tuval = tuvalNesnesi.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceCamera;
        tuval.worldCamera = kamera;
        tuval.planeDistance = 5f;
        tuval.sortingOrder = 100;
        var olcek = tuvalNesnesi.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1080f, 1080f);
        olcek.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Transform t = tuvalNesnesi.transform;

        // Sağdaki görev şeridi: 5 yuva + altta kurabiye. İçindekiler çizimdeki boyutlarıyla durur, şerit topluca küçültülür.
        Image serit = Gorsel("Panel", "GorevSeridi", t, 424f, 99f, true); // tıklamayı tutar: şeride basmak görev hareketi sayılmaz
        serit.transform.localScale = Vector3.one * PanelOlcegi;
        Gorsel("Kurabiye", "Kurabiye", serit.transform, -48f, -368f, false); // şimdilik sadece resim

        var halka = new GameObject("SeciliHalkasi", typeof(Image));
        Yerlestir(halka, serit.transform, 0f, 0f, 148f, 148f);
        halka.GetComponent<Image>().sprite = daire;
        halka.GetComponent<Image>().color = Renk("#FFE14D");
        halka.GetComponent<Image>().raycastTarget = false;

        string[] ikonlar = { "IkonTeker", "IkonHediye", "IkonRobot", "IkonBos", "IkonBos" };
        var yuvalar = new Object[ikonlar.Length];
        var tikler = new Object[ikonlar.Length];
        var yuvaDugmeleri = new Button[ikonlar.Length];
        for (int i = 0; i < ikonlar.Length; i++)
        {
            Image yuva = Gorsel(ikonlar[i], "GorevYuvasi" + (i + 1), serit.transform, 0f, 99f + (2 - i) * 138f, true);
            if (gorevler[i] == null) yuva.color = new Color(1f, 1f, 1f, 0.6f); // oyunu henüz yok
            yuvaDugmeleri[i] = yuva.gameObject.AddComponent<Button>();
            GameObject tik = Gorsel("IkonTik", "Tik", yuva.transform, 0f, 0f, false).gameObject;
            tik.SetActive(false);
            yuvalar[i] = yuva.rectTransform;
            tikler[i] = tik;
        }

        TMP_Text yakinda = Yazi("Yakinda", t, "Bu oyun yakında!", 52f, 115f, -250f, 600f, 80f, TextAlignmentOptions.Center, "#FFFFFF", true);
        yakinda.gameObject.SetActive(false);

        // Üst sıra: Zaman (sol), çanlar = haklar (orta), Skor (sağ)
        Image zaman = Gorsel("ZamanCubugu", "ZamanCubugu", t, -345f, 469f, false);
        Yazi("Etiket", zaman.transform, "Zaman", 38f, -57f, -1f, 170f, 60f, TextAlignmentOptions.Left, "#FFFFFF", false);
        TMP_Text sure = Yazi("Sure", zaman.transform, "2:00", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        Image skorCubugu = Gorsel("SkorCubugu", "SkorCubugu", t, 345f, 469f, false);
        Yazi("Etiket", skorCubugu.transform, "Skor", 38f, -57f, -1f, 170f, 60f, TextAlignmentOptions.Left, "#FFFFFF", false);
        TMP_Text skor = Yazi("Skor", skorCubugu.transform, "0", 46f, 81f, -1f, 130f, 60f, TextAlignmentOptions.Right, "#FFE14D", true);

        var canlar = new Object[]
        {
            Gorsel("Can", "Can1", t, -40f, 469f, false),
            Gorsel("Can", "Can2", t, 40f, 469f, false),
        };

        TMP_Text yakalandin = Yazi("Yakalandin", t, "YAKALANDIN!", 96f, 0f, 120f, 900f, 130f, TextAlignmentOptions.Center, "#FF5A5F", true);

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

        Image durdur = Gorsel("DugmeDurdur", "DugmeDurdur", t, -476f, 378f, true);
        durdur.gameObject.AddComponent<Button>();
        Image sesResmi = Gorsel("DugmeSes", "DugmeSes", t, -476f, 296f, true);
        sesResmi.gameObject.AddComponent<Button>();
        var ses = sesResmi.gameObject.AddComponent<SesDugmesi>();
        Bagla(ses, "simge", sesResmi);

        // Sonuç paneli (çizimi henüz yok; düz şekil)
        var panel = new GameObject("SonucPaneli", typeof(Image));
        Yerlestir(panel, t, 0f, 0f, 760f, 460f);
        panel.GetComponent<Image>().color = Renk("#2B3A67");
        TMP_Text sonuc = Yazi("SonucYazisi", panel.transform, "", 56f, 0f, 90f, 700f, 200f, TextAlignmentOptions.Center, "#FFFFFF", false);

        var dugme = new GameObject("YenidenDugmesi", typeof(Image), typeof(Button));
        Yerlestir(dugme, panel.transform, 0f, -120f, 420f, 110f);
        dugme.GetComponent<Image>().color = Renk("#3FA873");
        Yazi("Yazi", dugme.transform, "Yeniden oyna", 46f, 0f, 0f, 400f, 100f, TextAlignmentOptions.Center, "#FFFFFF", false);

        var bolum = new GameObject("BolumYoneticisi").AddComponent<BolumYoneticisi>();
        Bagla(bolum, "noelBaba", noel);
        ListeBagla(bolum, "gorevler", gorevler);
        ListeBagla(bolum, "elfParcalari", elf);
        Bagla(bolum, "elfGozleri", elf[0].GetComponentInParent<GozHareketi>());
        Bagla(bolum, "noelGozleri", noel.GetComponent<GozHareketi>());
        ListeBagla(bolum, "gorevYuvalari", yuvalar);
        ListeBagla(bolum, "yuvaTikleri", tikler);
        Bagla(bolum, "seciliHalkasi", halka.transform);
        Bagla(bolum, "yakindaYazisi", yakinda.gameObject);
        for (int i = 0; i < yuvaDugmeleri.Length; i++)
            UnityEventTools.AddIntPersistentListener(yuvaDugmeleri[i].onClick, bolum.GorevSec, i);
        Bagla(bolum, "sureYazisi", sure);
        Bagla(bolum, "skorYazisi", skor);
        ListeBagla(bolum, "canlar", canlar);
        Bagla(bolum, "canDolu", ArayuzSprite("Can"));
        Bagla(bolum, "canSoluk", ArayuzSprite("CanSoluk"));
        Bagla(bolum, "yakalandinYazisi", yakalandin);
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
                kenarliYazi = null;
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

        string malzemeYolu = FontKlasoru + "FredokaKenarli.mat";
        kenarliYazi = AssetDatabase.LoadAssetAtPath<Material>(malzemeYolu);
        if (kenarliYazi == null)
        {
            kenarliYazi = new Material(font.material);
            kenarliYazi.SetFloat(ShaderUtilities.ID_FaceDilate, 0.1f);
            kenarliYazi.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
            kenarliYazi.SetColor(ShaderUtilities.ID_OutlineColor, Renk("#7A3B12"));
            kenarliYazi.EnableKeyword("OUTLINE_ON");
            AssetDatabase.CreateAsset(kenarliYazi, malzemeYolu);
        }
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

    private static Sprite SpriteUret(string ad, bool yuvarlak)
    {
        const int n = 256;
        string yol = SpriteKlasoru + ad + ".png";
        var doku = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float uzaklik = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                float alfa = yuvarlak ? Mathf.Clamp01(n / 2f - uzaklik) : 1f;
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        File.WriteAllBytes(yol, doku.EncodeToPNG());
        Object.DestroyImmediate(doku);

        AssetDatabase.ImportAsset(yol);
        var ayar = (TextureImporter)AssetImporter.GetAtPath(yol);
        ayar.textureType = TextureImporterType.Sprite;
        ayar.spriteImportMode = SpriteImportMode.Single;
        ayar.spritePixelsPerUnit = n; // 1 birim = 1 sprite
        ayar.mipmapEnabled = false;
        ayar.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }
}
