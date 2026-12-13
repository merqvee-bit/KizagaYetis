using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Basit şekillerle deneme sahnesini kurar. Sadece editörde çalışır, oyunun içine girmez.
// DİKKAT: Yeniden çalıştırınca Bolum1 sahnesinin üstüne yazar.
public static class SahneKurucu
{
    private const string SpriteKlasoru = "Assets/_Oyun/Sprites/";
    private const string SahneYolu = "Assets/_Oyun/Scenes/Bolum1.unity";

    private static Sprite kare;
    private static Sprite daire;

    [MenuItem("Kizaga Yetis/Bolum 1 deneme sahnesini kur")]
    public static void Kur()
    {
        Directory.CreateDirectory(SpriteKlasoru);
        Directory.CreateDirectory("Assets/_Oyun/Scenes");
        kare = SpriteUret("Kare", false);
        daire = SpriteUret("Daire", true);

        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var kamera = new GameObject("Main Camera").AddComponent<Camera>();
        kamera.tag = "MainCamera";
        kamera.transform.position = new Vector3(0f, 0f, -10f);
        kamera.orthographic = true;
        kamera.orthographicSize = 5.4f;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Renk("#141B33");
        kamera.gameObject.AddComponent<AudioListener>();

        // Oda
        Sekil("Duvar", null, kare, "#2B3A67", 0f, 0f, 10.8f, 10.8f, -10);
        Sekil("Zemin", null, kare, "#5B4636", 0f, -3.9f, 10.8f, 3f, -9);

        NoelBaba noel = NoelKur();

        // Elf
        SpriteRenderer elf = Sekil("Elf", null, kare, "#59BF73", -4.1f, 0.9f, 1.1f, 1.5f, 0);
        Sekil("Kafa", elf.transform, daire, "#F2C9A0", 0f, 0.75f, 0.9f, 0.66f, 1);

        TekerlekGorevi gorev = GorevKur();
        BolumKur(kamera, noel, gorev, elf);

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

    private static NoelBaba NoelKur()
    {
        var kok = new GameObject("NoelBaba");
        kok.transform.position = new Vector3(0f, 2.3f, 0f);
        Sekil("Govde", kok.transform, daire, "#C8323C", 0f, 0f, 2.6f, 2.6f, 0);
        Sekil("Kafa", kok.transform, daire, "#C8323C", 0f, 1.35f, 1.5f, 1.5f, 1);
        Sekil("Ponpon", kok.transform, daire, "#FFF6E6", 0f, 2.1f, 0.4f, 0.4f, 2);

        var yuz = new GameObject("Yuz");
        yuz.transform.SetParent(kok.transform, false);
        Sekil("Ten", yuz.transform, daire, "#F2C9A0", 0f, 1.35f, 1.15f, 1.15f, 3);
        Sekil("Sakal", yuz.transform, daire, "#FFF6E6", 0f, 0.85f, 1.2f, 0.9f, 4);
        Sekil("SolGoz", yuz.transform, daire, "#141B33", -0.25f, 1.5f, 0.18f, 0.18f, 5);
        Sekil("SagGoz", yuz.transform, daire, "#141B33", 0.25f, 1.5f, 0.18f, 0.18f, 5);

        var unlem = new GameObject("Unlem");
        unlem.transform.SetParent(kok.transform, false);
        Sekil("Cizgi", unlem.transform, kare, "#FFD24A", 1.5f, 1.75f, 0.3f, 1f, 6);
        Sekil("Nokta", unlem.transform, daire, "#FFD24A", 1.5f, 0.95f, 0.34f, 0.34f, 6);

        var noel = kok.AddComponent<NoelBaba>();
        Bagla(noel, "yuz", yuz);
        Bagla(noel, "unlem", unlem);
        return noel;
    }

    private static TekerlekGorevi GorevKur()
    {
        var kok = new GameObject("TekerlekGorevi");
        Sekil("KamyonKasa", kok.transform, kare, "#E0A23B", 0.8f, -0.75f, 6.4f, 1.3f, 0);
        Sekil("KamyonKabin", kok.transform, kare, "#4FA3C7", -3.2f, -0.5f, 1.5f, 1.8f, 0);

        var yuvalar = new Object[4];
        var tekerlekler = new Object[4];
        float[] yuvaX = { -3.2f, -0.9f, 1.2f, 3.3f };
        float[] yerX = { -3.6f, -1.2f, 1.2f, 3.6f };
        for (int i = 0; i < 4; i++)
        {
            yuvalar[i] = Sekil("Yuva" + (i + 1), kok.transform, daire, "#141B33", yuvaX[i], -1.6f, 1.2f, 1.2f, 1).transform;
            tekerlekler[i] = TekerlekKur(i + 1, kok.transform, yerX[i], -4.2f);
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

        SpriteRenderer resim = Sekil("Resim", kok.transform, daire, "#8C93A8", 0f, 0f, 1.1f, 1.1f, 2);
        Sekil("Cizgi", resim.transform, kare, "#FFF6E6", 0f, 0f, 0.7f, 0.14f, 3); // dönüş görünsün diye

        SpriteRenderer cubuk = Sekil("Cubuk", kok.transform, kare, "#141B33", 0f, -0.85f, 1.2f, 0.22f, 3);
        var dolgu = new GameObject("Dolgu").transform; // sol kenardan büyür
        dolgu.SetParent(cubuk.transform, false);
        dolgu.localPosition = new Vector3(-0.5f, 0f, 0f);
        Sekil("DolguResmi", dolgu, kare, "#59D99A", 0.5f, 0f, 1f, 1f, 4);

        var tekerlek = kok.AddComponent<Tekerlek>();
        Bagla(tekerlek, "resim", resim);
        Bagla(tekerlek, "dolguCubugu", dolgu);
        return tekerlek;
    }

    private static void BolumKur(Camera kamera, NoelBaba noel, TekerlekGorevi gorev, SpriteRenderer elf)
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
        TMP_Text sure = Yazi("Sure", t, "2:00", 64f, -410f, 480f, 220f, 80f);
        TMP_Text hak = Yazi("Hak", t, "Hak: 2", 48f, 410f, 480f, 220f, 80f);
        TMP_Text yakalandin = Yazi("Yakalandin", t, "YAKALANDIN!", 90f, 0f, 60f, 900f, 130f);
        yakalandin.color = Renk("#FF5A5F");

        var panel = new GameObject("SonucPaneli", typeof(Image));
        Yerlestir(panel, t, 0f, 0f, 760f, 460f);
        panel.GetComponent<Image>().color = Renk("#141B33");
        TMP_Text sonuc = Yazi("SonucYazisi", panel.transform, "", 60f, 0f, 90f, 700f, 200f);

        var dugme = new GameObject("YenidenDugmesi", typeof(Image), typeof(Button));
        Yerlestir(dugme, panel.transform, 0f, -120f, 420f, 110f);
        dugme.GetComponent<Image>().color = Renk("#3FA873");
        Yazi("Yazi", dugme.transform, "Yeniden oyna", 46f, 0f, 0f, 400f, 100f);

        var bolum = new GameObject("BolumYoneticisi").AddComponent<BolumYoneticisi>();
        Bagla(bolum, "noelBaba", noel);
        Bagla(bolum, "gorev", gorev);
        Bagla(bolum, "elf", elf);
        Bagla(bolum, "sureYazisi", sure);
        Bagla(bolum, "hakYazisi", hak);
        Bagla(bolum, "yakalandinYazisi", yakalandin);
        Bagla(bolum, "sonucPaneli", panel);
        Bagla(bolum, "sonucYazisi", sonuc);
        UnityEventTools.AddPersistentListener(dugme.GetComponent<Button>().onClick, bolum.YenidenBasla);
    }

    // --- Yardımcılar ---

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

    private static TMP_Text Yazi(string ad, Transform ust, string metin, float punto, float x, float y, float en, float boy)
    {
        var nesne = new GameObject(ad, typeof(TextMeshProUGUI));
        Yerlestir(nesne, ust, x, y, en, boy);
        var yazi = nesne.GetComponent<TextMeshProUGUI>();
        yazi.text = metin;
        yazi.fontSize = punto;
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.color = Renk("#FFF6E6");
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
