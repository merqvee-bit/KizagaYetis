using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// SahneKurucu'nun ortak araçları: resim, yazı, düğme, panel koyma ve Inspector alanlarını doldurma.
public static partial class SahneKurucu
{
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

    private static Sprite SpriteBul(string yol) => AssetDatabase.LoadAssetAtPath<Sprite>(SpriteKlasoru + yol + ".png");

    // --- Arayüz parçaları ---

    // Arayüz resmi, verilen ene göre (boy çizimden çıkar). Çizim yoksa null döner.
    private static Image ResimKoy(string yol, Transform ust, float x, float y, float en)
    {
        Sprite sprite = SpriteBul(yol);
        if (sprite == null) return null;
        var nesne = new GameObject(Path.GetFileName(yol), typeof(Image));
        Yerlestir(nesne, ust, x, y, en, en * sprite.rect.height / sprite.rect.width);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = sprite;
        resim.raycastTarget = false;
        return resim;
    }

    // Köşeleri yuvarlak düz renk kutu.
    private static Image KutuKoy(string ad, Transform ust, string renk, float x, float y, float en, float boy, float kose, bool tiklanir = false)
    {
        var nesne = new GameObject(ad, typeof(Image));
        Yerlestir(nesne, ust, x, y, en, boy);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = kutu;
        resim.type = Image.Type.Sliced;
        resim.pixelsPerUnitMultiplier = KoseYaricapi * 100f / kose; // köşe bu kadar piksel görünür
        resim.color = Renk(renk);
        resim.raycastTarget = tiklanir;
        return resim;
    }

    private static Image DaireKoy(string ad, Transform ust, string renk, float x, float y, float cap)
    {
        var nesne = new GameObject(ad, typeof(Image));
        Yerlestir(nesne, ust, x, y, cap, cap);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = daire;
        resim.color = Renk(renk);
        resim.raycastTarget = false;
        return resim;
    }

    // Çizilmiş düğme (DugmeYesil / DugmePembe) + yazı. Yanlardaki yuvarlak köşeler her ende aynı kalır, ortası uzar.
    // Düğmenin kendisi çizimin arkasındaki ışıktır: fare üstüne gelince kenarından sarı görünür.
    private static Button DugmeKoy(string ad, Transform ust, string metin, float x, float y, float en, float boy, bool yesil, UnityAction tiklama)
    {
        Image isik = KutuKoy(ad, ust, "#FFFFFF", x, y, en + 8f, boy + 8f, boy * 0.34f, true);
        Sprite sprite = DugmeSprite(yesil ? "DugmeYesil" : "DugmePembe");
        var nesne = new GameObject("Zemin", typeof(Image));
        Yerlestir(nesne, isik.transform, 0f, 0f, en, boy);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = sprite;
        resim.type = Image.Type.Sliced;
        resim.pixelsPerUnitMultiplier = sprite.rect.height / (boy * GorselIceAktarma.BirimBasinaPiksel / 100f);
        resim.raycastTarget = false;
        Sigdir(Yazi("Yazi", isik.transform, metin, boy * 0.46f, 0f, 1f, en - boy * 0.5f, boy - 12f, TextAlignmentOptions.Center, "#FFFFFF", false));

        var dugme = isik.gameObject.AddComponent<Button>();
        Tepki(dugme);
        if (tiklama != null) UnityEventTools.AddPersistentListener(dugme.onClick, tiklama);
        return dugme;
    }

    // Düğme çiziminin yan kenarlarını "uzamaz" diye işaretler (resmin kendisi değişmez, sadece Unity ayarı).
    private static Sprite DugmeSprite(string ad)
    {
        string yol = SpriteKlasoru + "Arayuz/" + ad + ".png";
        var ayar = (TextureImporter)AssetImporter.GetAtPath(yol);
        if (ayar.spriteBorder == Vector4.zero)
        {
            float yan = Mathf.Round(ArayuzSprite(ad).rect.height * 0.42f);
            ayar.spriteBorder = new Vector4(yan, 0f, yan, 0f);
            ayar.SaveAndReimport();
        }
        return ArayuzSprite(ad);
    }

    // Işık sadece fare üstündeyken (sarı) ve basılıyken (turuncu) görünür.
    private static void Tepki(Button dugme)
    {
        ColorBlock renkler = dugme.colors;
        renkler.normalColor = renkler.selectedColor = renkler.disabledColor = new Color(1f, 1f, 1f, 0f);
        renkler.highlightedColor = Renk("#FFE14D");
        renkler.pressedColor = Renk("#FF9A2E");
        dugme.colors = renkler;
    }
    // Metin kutuya sığmazsa küçülür.
    private static TMP_Text Sigdir(TMP_Text yazi)
    {
        yazi.enableAutoSizing = true;
        yazi.fontSizeMax = yazi.fontSize;
        yazi.fontSizeMin = 16f;
        return yazi;
    }

    // Çocuklarını ortalayarak dizer; gizlenen düğmenin (tarayıcıda "Çıkış") yeri boş kalmaz.
    private static Transform Dizi(string ad, Transform ust, float x, float y, float en, float boy, bool yatay, float aralik)
    {
        var nesne = new GameObject(ad, yatay ? typeof(HorizontalLayoutGroup) : typeof(VerticalLayoutGroup));
        Yerlestir(nesne, ust, x, y, en, boy);
        var dizi = nesne.GetComponent<HorizontalOrVerticalLayoutGroup>();
        dizi.childAlignment = TextAnchor.MiddleCenter;
        dizi.spacing = aralik;
        dizi.childControlWidth = dizi.childControlHeight = false;
        dizi.childForceExpandWidth = dizi.childForceExpandHeight = false;
        return nesne.transform;
    }

    // Bütün ekranı kaplayan koyu perde; arkasındakilere basılmasını engeller.
    private static Transform PerdeKoy(string ad, Transform ust, float koyuluk)
    {
        var nesne = new GameObject(ad, typeof(Image));
        var rt = (RectTransform)nesne.transform;
        rt.SetParent(ust, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        nesne.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.2f, koyuluk);
        return rt;
    }

    // Perde + SonucPaneli çizimi + başlık. Dönen nesne çizimin kendisi: 902 x 752, krem alan y 225 ile -175 arası.
    // Çağıran işi bitince perdeyi (govde.parent) kapatır; paneller sahneye hep kapalı kaydedilir.
    private static Transform PanelKur(string ad, Transform ust, string baslik, float olcek)
    {
        Transform govde = Gorsel("SonucPaneli", "Govde", PerdeKoy(ad, ust, 0.65f), 0f, -20f, true).transform;
        govde.localScale = new Vector3(olcek, olcek, 1f);
        Sigdir(Yazi("Baslik", govde, baslik, 58f, 0f, 323f, 550f, 84f, TextAlignmentOptions.Center, "#FFFFFF", false));
        return govde;
    }

    private static TMP_Text YaziBul(Transform ust, string ad) => ust.Find(ad).GetComponent<TMP_Text>();

    // --- Şirket logosu ---

    // Logo Tasarim/Logo/ klasöründen projeye kopyalanır; çevresindeki boş beyaz kenar kesilir ki kartı doldurabilsin.
    // Dosya yoksa hiçbir şey yapmaz, logonun yeri boş kalır.
    private static Sprite LogoHazirla()
    {
        const string klasor = SpriteKlasoru + "Logo/";
        const string kaynakKlasor = "../Tasarim/Logo";
        if (Directory.Exists(kaynakKlasor))
            foreach (string dosya in Directory.GetFiles(kaynakKlasor))
            {
                string uzanti = Path.GetExtension(dosya).ToLowerInvariant();
                if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg") continue;
                Directory.CreateDirectory(klasor);
                string hedef = klasor + "ToyzzShop.png";
                File.WriteAllBytes(hedef, KenariKes(File.ReadAllBytes(dosya)));
                AssetDatabase.ImportAsset(hedef);
                return AssetDatabase.LoadAssetAtPath<Sprite>(hedef);
            }
        Debug.LogWarning("LOGO_YOK: Tasarim/Logo/ içinde PNG ya da JPG bulunamadı; logonun yeri boş bırakıldı.");
        return null;
    }

    // Resmin çevresindeki saydam ya da beyaz boşluğu keser (birkaç piksel pay bırakır), PNG olarak döner.
    public static byte[] KenariKes(byte[] dosya)
    {
        var kaynak = new Texture2D(2, 2);
        kaynak.LoadImage(dosya);
        Color32[] p = kaynak.GetPixels32();
        int en = kaynak.width, boy = kaynak.height;
        int sol = en, sag = -1, alt = boy, ust = -1;
        for (int y = 0; y < boy; y++)
            for (int x = 0; x < en; x++)
            {
                Color32 c = p[y * en + x];
                if (c.a < 20 || (c.r > 245 && c.g > 245 && c.b > 245)) continue;
                sol = Mathf.Min(sol, x); sag = Mathf.Max(sag, x);
                alt = Mathf.Min(alt, y); ust = Mathf.Max(ust, y);
            }
        if (sag < 0) return dosya; // boş resim
        const int pay = 4;
        sol = Mathf.Max(0, sol - pay); alt = Mathf.Max(0, alt - pay);
        sag = Mathf.Min(en - 1, sag + pay); ust = Mathf.Min(boy - 1, ust + pay);
        var kesik = new Texture2D(sag - sol + 1, ust - alt + 1, TextureFormat.RGBA32, false);
        kesik.SetPixels(kaynak.GetPixels(sol, alt, kesik.width, kesik.height));
        byte[] png = kesik.EncodeToPNG();
        Object.DestroyImmediate(kaynak);
        Object.DestroyImmediate(kesik);
        return png;
    }

    // Logo, LogoYeri çiziminin (mor kenarlı kart) içine konur ve kartı neredeyse doldurur.
    // Kart logonun oranına göre uzar (köşeleri bozulmaz); kartın ekran kenarına bakan kenarı eski yerinde kalır.
    private static void LogoKoy(Transform ust, float x, float y, float en)
    {
        float pay = en * 0.055f; // kenar çizgisi + az boşluk
        float oran = logo != null ? logo.rect.width / logo.rect.height : 2.68f;
        float logoBoyu = (en - 2f * pay) / oran;
        float boy = logoBoyu + 2f * pay;
        y += Mathf.Sign(y) * (en / 2.68f - boy) / 2f; // eski kart 2,68:1 idi
        var yer = new GameObject("LogoYeri", typeof(RectTransform));
        Yerlestir(yer, ust, x, y, en, boy);
        if (logo == null) return;

        Sprite kart = KenarliSprite("Menu/LogoYeri", 0.2f);
        var kartNesnesi = new GameObject("Kart", typeof(Image));
        Yerlestir(kartNesnesi, yer.transform, 0f, 0f, en, boy);
        var kartResmi = kartNesnesi.GetComponent<Image>();
        kartResmi.sprite = kart;
        kartResmi.type = Image.Type.Sliced;
        kartResmi.pixelsPerUnitMultiplier = kart.rect.width / en * 100f / kart.pixelsPerUnit; // köşeler kartla birlikte ölçeklenir
        kartResmi.raycastTarget = false;
        KutuKoy("Beyaz", yer.transform, "#FFFFFF", 0f, 0f, en - pay * 0.9f, boy - pay * 0.9f, en * 0.04f); // logonun zemini beyaz, kartınki hafif mor; kare belli olmasın

        var nesne = new GameObject("ToyzzShopLogosu", typeof(Image));
        Yerlestir(nesne, yer.transform, 0f, 0f, en - 2f * pay, logoBoyu);
        var resim = nesne.GetComponent<Image>();
        resim.sprite = logo;
        resim.preserveAspect = true; // logonun oranı bozulmaz
        resim.raycastTarget = false;
    }

    // Çizimin kenarlarını "uzamaz" diye işaretler (köşeler korunur, ortası uzar). oran: kenarın kısa kenara oranı.
    private static Sprite KenarliSprite(string yol, float oran)
    {
        string dosya = SpriteKlasoru + yol + ".png";
        var ayar = (TextureImporter)AssetImporter.GetAtPath(dosya);
        Sprite sprite = SpriteBul(yol);
        float kenar = Mathf.Round(Mathf.Min(sprite.rect.width, sprite.rect.height) * oran);
        if (ayar.spriteBorder != Vector4.one * kenar)
        {
            ayar.spriteBorder = Vector4.one * kenar;
            ayar.SaveAndReimport();
            sprite = SpriteBul(yol);
        }
        return sprite;
    }

    // --- Yıldız, kar, parıltı ---

    // Beş köşeli yıldız (beyaz; rengi kullanılan yerde verilir). Kenarları yumuşak olsun diye her piksel 4x4 örneklenir.
    private static float YildizSaydamligi(float x, float y)
    {
        int icinde = 0;
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                if (YildizIcinde(x - 0.5f + (i + 0.5f) / 4f, y - 0.5f + (j + 0.5f) / 4f)) icinde++;
        return icinde / 16f;
    }

    private static bool YildizIcinde(float x, float y)
    {
        var koseler = new Vector2[10];
        for (int k = 0; k < 10; k++)
        {
            float aci = Mathf.PI / 2f + k * Mathf.PI / 5f;
            float r = k % 2 == 0 ? 124f : 54f;
            koseler[k] = new Vector2(128f + r * Mathf.Cos(aci), 122f + r * Mathf.Sin(aci));
        }
        bool icinde = false; // çokgenin içinde mi (ışın yöntemi)
        for (int a = 0, b = 9; a < 10; b = a++)
            if ((koseler[a].y > y) != (koseler[b].y > y) &&
                x < (koseler[b].x - koseler[a].x) * (y - koseler[a].y) / (koseler[b].y - koseler[a].y) + koseler[a].x)
                icinde = !icinde;
        return icinde;
    }

    // Yıldızlar ortadan dışarı saçılır. Üst nesne arayüzdeyse ölçüler piksel, dünyadaysa üst nesnenin ölçüsü.
    private static YildizPatlamasi PatlamaKoy(Transform ust, float x, float y, int sayi, float uzaklik, float boy, int sira)
    {
        bool arayuz = ust is RectTransform;
        var nesne = arayuz ? new GameObject("YildizPatlamasi", typeof(RectTransform)) : new GameObject("YildizPatlamasi");
        nesne.transform.SetParent(ust, false);
        nesne.transform.localPosition = new Vector3(x, y, 0f);
        var patlama = nesne.AddComponent<YildizPatlamasi>();
        ListeBagla(patlama, "sekiller", new Object[] { yildiz, ArayuzSprite("Parilti") });
        var so = new SerializedObject(patlama);
        SerializedProperty renkler = so.FindProperty("renkler");
        string[] kodlar = { "#FFD23F", "#FFFFFF", "#FF9A2E", "#FFF3A8", "#FF5C7A" };
        renkler.arraySize = kodlar.Length;
        for (int i = 0; i < kodlar.Length; i++) renkler.GetArrayElementAtIndex(i).colorValue = Renk(kodlar[i]);
        so.FindProperty("sayi").intValue = sayi;
        so.FindProperty("uzaklik").floatValue = uzaklik;
        so.FindProperty("boy").floatValue = boy;
        so.FindProperty("sira").intValue = sira;
        so.ApplyModifiedPropertiesWithoutUndo();
        return patlama;
    }

    // Kar. Dünyada: arka plandaki gökyüzü rengini (#5566C4, pencere ve garaj kapısının dışı) bulup oradan maske yapar;
    // taneler sadece o gökyüzünde görünür, arka planın hemen önünde, her şeyin arkasında çizilir.
    private static void KarKoy(string arkaPlanYolu, string maskeAdi, Vector2 yer, Vector2 boyut, int arkaPlanSirasi)
    {
        Rect gok = KarMaskesiYaz(arkaPlanYolu, maskeAdi); // gökyüzünün kapladığı alan, 0-1 arası
        if (gok.width <= 0f) return;
        Sprite maskeResmi = SpriteBul(maskeAdi);
        var maske = new GameObject("KarMaskesi").AddComponent<SpriteMask>();
        maske.sprite = maskeResmi;
        maske.alphaCutoff = 0.5f;
        maske.transform.position = yer;
        maske.transform.localScale = new Vector3(boyut.x / maskeResmi.bounds.size.x, boyut.y / maskeResmi.bounds.size.y, 1f);

        Vector2 alan = Vector2.Scale(gok.size, boyut) + Vector2.one * 0.4f;
        Vector2 orta = yer - boyut / 2f + Vector2.Scale(gok.center, boyut);
        var kar = new GameObject("Kar").AddComponent<KarYagisi>();
        kar.transform.position = new Vector3(orta.x, orta.y, -0.05f); // aynı sıradaki arka planın önünde
        KarAyarla(kar, alan, Mathf.Clamp(Mathf.RoundToInt(alan.x * alan.y * 5f), 12, 90), 0.05f, 0.13f, 0.55f, arkaPlanSirasi, true);
    }

    private static void KarAyarla(KarYagisi kar, Vector2 alan, int sayi, float enKucuk, float enBuyuk, float hiz, int sira, bool maskeIcinde)
    {
        Bagla(kar, "tane", daire);
        var so = new SerializedObject(kar);
        so.FindProperty("alan").vector2Value = alan;
        so.FindProperty("sayi").intValue = sayi;
        so.FindProperty("enKucuk").floatValue = enKucuk;
        so.FindProperty("enBuyuk").floatValue = enBuyuk;
        so.FindProperty("hiz").floatValue = hiz;
        so.FindProperty("sira").intValue = sira;
        so.FindProperty("maskeIcinde").boolValue = maskeIcinde;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Gökyüzü rengindeki pikseller dolu, gerisi boş; en fazla 480 piksel enli küçük resim. Gökyüzünün kapladığı alanı döner.
    private static Rect KarMaskesiYaz(string arkaPlanYolu, string maskeAdi)
    {
        var kaynak = new Texture2D(2, 2);
        kaynak.LoadImage(File.ReadAllBytes(arkaPlanYolu));
        Color32[] p = kaynak.GetPixels32();
        int en = kaynak.width, boy = kaynak.height;
        int k = Mathf.Max(1, en / 480); // bir maske pikseli = k x k arka plan pikseli
        int men = en / k, mboy = boy / k;
        var m = new Color32[men * mboy];
        int sol = men, sag = -1, alt = mboy, ust = -1;
        for (int my = 0; my < mboy; my++)
            for (int mx = 0; mx < men; mx++)
            {
                int gokSayisi = 0;
                for (int y = my * k; y < my * k + k; y++)
                    for (int x = mx * k; x < mx * k + k; x++)
                    {
                        Color32 c = p[y * en + x];
                        if (Mathf.Abs(c.r - 0x55) + Mathf.Abs(c.g - 0x66) + Mathf.Abs(c.b - 0xC4) < 40) gokSayisi++;
                    }
                byte a = (byte)(255 * gokSayisi / (k * k));
                m[my * men + mx] = new Color32(255, 255, 255, a);
                if (a < 128) continue;
                sol = Mathf.Min(sol, mx); sag = Mathf.Max(sag, mx);
                alt = Mathf.Min(alt, my); ust = Mathf.Max(ust, my);
            }
        Object.DestroyImmediate(kaynak);
        if (sag < 0) { Debug.LogWarning("Kar: gökyüzü bulunamadı: " + arkaPlanYolu); return Rect.zero; }

        var maske = new Texture2D(men, mboy, TextureFormat.RGBA32, false);
        maske.SetPixels32(m);
        string yol = SpriteKlasoru + maskeAdi + ".png";
        File.WriteAllBytes(yol, maske.EncodeToPNG());
        Object.DestroyImmediate(maske);
        AssetDatabase.ImportAsset(yol);
        return Rect.MinMaxRect(sol / (float)men, alt / (float)mboy, (sag + 1f) / men, (ust + 1f) / mboy);
    }

    // --- Yazı malzemeleri ---
    // Fredoka'dan TextMeshPro fontu ve koyu kenarlı yazı malzemesi üretir (bir kez).
    private static void FontHazirla()
    {
        string fontYolu = FontKlasoru + "FredokaSDF.asset";
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontYolu);
        var kaynak = AssetDatabase.LoadAssetAtPath<Font>(FontKlasoru + "Fredoka-Turkce.ttf");
        if (font == null)
        {
            if (kaynak == null)
            {
                Debug.LogWarning("Fredoka-Turkce.ttf bulunamadı; TextMeshPro'nun varsayılan fontu kullanılıyor.");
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
        HarfleriEkle(kaynak);

        kenarliYazi = KenarliMalzeme("FredokaKenarli", "#7A3B12", 0.1f, 0.22f);
        beyazKenarliYazi = KenarliMalzeme("FredokaBeyazKenarli", "#FFFFFF", 0.35f, 0.45f); // fontun izin verdiği en kalın kenar
        yesilKenarliYazi = KenarliMalzeme("FredokaYesilKenarli", "#1C7A5E", 0.25f, 0.35f);
    }

    // Oyunda ve isim kutusunda geçebilecek bütün harf ve rakamlar fontta hazır dursun; hiçbiri başka fonttan gelmesin.
    private const string Harfler = "ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZabcçdefgğhıijklmnoöpqrsştuüvwxyz0123456789 .,:;!?+-'\"()/%_…";

    private static void HarfleriEkle(Font kaynak)
    {
        if (kaynak != null && font.sourceFontFile != kaynak)
        {
            var so = new SerializedObject(font);
            so.FindProperty("m_SourceFontFile").objectReferenceValue = kaynak;
            so.FindProperty("m_SourceFontFileGUID").stringValue = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(kaynak));
            so.ApplyModifiedPropertiesWithoutUndo();
            font.ClearFontAssetData(); // eski dosyadan üretilen harfler gitsin
        }
        if (!font.TryAddCharacters(Harfler, out string eksik)) Debug.LogError("FONT_EKSIK: " + eksik);
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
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

    // Sahnenin müziği + bütün sesler (Audio/<ad>.wav).
    private static void SeslerKoy(string muzik)
    {
        var sesler = new GameObject("Sesler").AddComponent<Sesler>();
        Bagla(sesler, "muzik", SesBul(muzik));
        ListeBagla(sesler, "sesler", System.Array.ConvertAll(System.Enum.GetNames(typeof(Ses)), ad => (Object)SesBul(ad)));
    }

    private static AudioClip SesBul(string ad)
    {
        var ses = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Oyun/Audio/" + ad + ".wav");
        if (ses == null) Debug.LogError("Ses bulunamadı: " + ad);
        return ses;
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

    private static void TamSayiBagla(Object hedef, string alan, int deger)
    {
        var so = new SerializedObject(hedef);
        so.FindProperty(alan).intValue = deger;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void RenkBagla(Object hedef, string alan, string renk)
    {
        var so = new SerializedObject(hedef);
        so.FindProperty(alan).colorValue = Renk(renk);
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
