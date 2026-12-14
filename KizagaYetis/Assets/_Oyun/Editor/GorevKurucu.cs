using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Dokuz oyunun prefab'larını üretir: Prefabs/Gorev/<Oyun>.prefab, ikinci gelişi daha zorsa <Oyun>Zor.prefab. Sadece editörde çalışır.
// Prefab bir kez oluşturulur; sonraki kurulumlarda sadece çizimleri yenilenir.
// Yani prefab'ın Inspector'ında değiştirilen zorluk sayıları sahne yeniden kurulunca KAYBOLMAZ.
public static class GorevKurucu
{
    public const string PrefabKlasoru = "Assets/_Oyun/Prefabs/Gorev/";
    private const string CizimKlasoru = "Assets/_Oyun/Sprites/Gorev/";

    private class Tanim
    {
        public Type Tip;
        public string Baslik, Ipucu;
        public Tanim(Type tip, string baslik, string ipucu) { Tip = tip; Baslik = baslik; Ipucu = ipucu; }
    }

    // Anahtar = çizim klasörünün ve ikonun adı.
    private static readonly Dictionary<string, Tanim> Oyunlar = new Dictionary<string, Tanim>
    {
        { "Boyama", new Tanim(typeof(BoyamaGorevi), "Boyama", "Basılı tut, fırçayı gezdir!") },
        { "Dikme", new Tanim(typeof(DikmeGorevi), "Ayıcık dikme", "İğneyi noktalara sırayla sürükle!") },
        { "Paketleme", new Tanim(typeof(PaketlemeGorevi), "Hediye paketleme", "Kapakları sırayla kapat, fiyongu tak!") },
        { "RobotPili", new Tanim(typeof(RobotPiliGorevi), "Robot pili", "Tıkla döndür, doğru yöne tak!") },
        { "Tren", new Tanim(typeof(TrenGorevi), "Tren dizme", "Vagonları sırasına diz!") },
        { "Pamuk", new Tanim(typeof(PamukGorevi), "Pamuk doldurma", "Ayıcığa basılı tut, yeşilde bırak!") },
        { "Ksilofon", new Tanim(typeof(KsilofonGorevi), "Ksilofon", "Gösterilen sırayla çal!") },
        { "Kurma", new Tanim(typeof(KurmaGorevi), "Oyuncağı kurma", "Anahtarı daire çizerek çevir!") },
        { "KizakParlatma", new Tanim(typeof(KizakParlatmaGorevi), "Kızak parlatma", "Lekeleri ileri geri ov!") },
    };

    // İkinci gelişteki zorluk (PLAN.md bölüm 4). Ayrı prefab olur: Dikme.prefab kolay, DikmeZor.prefab zor.
    private const string ZorEki = "Zor";
    private static readonly Dictionary<string, Action<SerializedObject>> Zorluklar = new Dictionary<string, Action<SerializedObject>>
    {
        { "Dikme", so => so.FindProperty("dikisSayisi").intValue = 9 },
        { "Boyama", so => so.FindProperty("fircaYaricapi").floatValue = 17f },
        { "Kurma", so => so.FindProperty("gerekenTur").floatValue = 6f },
        { "Tren", so => so.FindProperty("vagonSayisi").intValue = 4 },
        { "Paketleme", so => so.FindProperty("kutuSayisi").intValue = 2 },
        { "Ksilofon", so => NotalariYaz(so.FindProperty("notaSayilari"), 3, 4, 5) },
    };

    private static void NotalariYaz(SerializedProperty liste, params int[] notalar)
    {
        liste.arraySize = notalar.Length;
        for (int i = 0; i < notalar.Length; i++) liste.GetArrayElementAtIndex(i).intValue = notalar[i];
    }

    // Prefab'ı hazırlar ve sahneye bir kopyasını koyar. prefabAdi: "Dikme" ya da "DikmeZor".
    public static Gorev Koy(string prefabAdi, Transform ust, TemelSekiller sekiller)
    {
        Directory.CreateDirectory(PrefabKlasoru);
        string yol = PrefabKlasoru + prefabAdi + ".prefab";
        bool zor = prefabAdi.EndsWith(ZorEki);
        string oyun = zor ? prefabAdi.Substring(0, prefabAdi.Length - ZorEki.Length) : prefabAdi; // çizim ve ikonun adı
        Tanim tanim = Oyunlar[oyun];
        bool yeni = !File.Exists(yol);

        GameObject kok = yeni ? new GameObject(prefabAdi, tanim.Tip) : PrefabUtility.LoadPrefabContents(yol);
        var so = new SerializedObject(kok.GetComponent<Gorev>());
        if (yeni)
        {
            so.FindProperty("baslik").stringValue = tanim.Baslik;
            so.FindProperty("ipucu").stringValue = tanim.Ipucu;
            if (zor) Zorluklar[oyun](so);
        }
        CizimleriYaz(so.FindProperty("cizimler"), CizimleriBul(oyun));
        SerializedProperty temel = so.FindProperty("sekiller");
        temel.FindPropertyRelative("kare").objectReferenceValue = sekiller.kare;
        temel.FindPropertyRelative("daire").objectReferenceValue = sekiller.daire;
        temel.FindPropertyRelative("kutu").objectReferenceValue = sekiller.kutu;
        temel.FindPropertyRelative("font").objectReferenceValue = sekiller.font;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(kok, yol);
        if (yeni) UnityEngine.Object.DestroyImmediate(kok);
        else PrefabUtility.UnloadPrefabContents(kok);

        var kopya = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(yol), ust);
        kopya.name = oyun;
        return kopya.GetComponent<Gorev>();
    }

    // Klasördeki PNG'ler + Yerlesim.json'daki yerleri. Dosya yoksa liste eksik kalır, oyun basit şekil gösterir.
    private static List<GorevCizimi> CizimleriBul(string oyun)
    {
        var sonuc = new List<GorevCizimi>();
        string klasor = CizimKlasoru + oyun;
        if (Directory.Exists(klasor))
        {
            List<YerlesimSatiri> satirlar = YerlesimSatiri.Oku(CizimKlasoru + "Yerlesim.json");
            foreach (string dosya in Directory.GetFiles(klasor, "*.png"))
            {
                string ad = Path.GetFileNameWithoutExtension(dosya);
                var cizim = new GorevCizimi { ad = ad, resim = AssetDatabase.LoadAssetAtPath<Sprite>(klasor + "/" + ad + ".png") };
                YerlesimSatiri satir = satirlar.Find(s => s.oyun == oyun && s.ad == ad);
                if (satir != null)
                {
                    cizim.yeriVar = true;
                    cizim.yer = new Vector2(satir.x, satir.y);
                    cizim.boyut = new Vector2(satir.en, satir.boy);
                }
                sonuc.Add(cizim);
            }
        }

        var cubuk = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Oyun/Sprites/Arayuz/IlerlemeCubugu.png");
        if (cubuk != null) sonuc.Add(new GorevCizimi { ad = "IlerlemeCubugu", resim = cubuk }); // ortak; yerini oyun belirler
        return sonuc;
    }

    private static void CizimleriYaz(SerializedProperty liste, List<GorevCizimi> cizimler)
    {
        liste.arraySize = cizimler.Count;
        for (int i = 0; i < cizimler.Count; i++)
        {
            SerializedProperty satir = liste.GetArrayElementAtIndex(i);
            satir.FindPropertyRelative("ad").stringValue = cizimler[i].ad;
            satir.FindPropertyRelative("resim").objectReferenceValue = cizimler[i].resim;
            satir.FindPropertyRelative("yeriVar").boolValue = cizimler[i].yeriVar;
            satir.FindPropertyRelative("yer").vector2Value = cizimler[i].yer;
            satir.FindPropertyRelative("boyut").vector2Value = cizimler[i].boyut;
        }
    }
}

// Yerlesim.json dosyalarının bir satırı: çizimin adı, yeri (ortası) ve boyu.
[Serializable]
public class YerlesimSatiri
{
    public string oyun;
    public string ad;
    public float x, y, en, boy;
    public int sira;

    [Serializable]
    private class Liste { public List<YerlesimSatiri> satirlar; }

    public static List<YerlesimSatiri> Oku(string yol)
    {
        if (!File.Exists(yol)) return new List<YerlesimSatiri>();
        return JsonUtility.FromJson<Liste>("{\"satirlar\":" + File.ReadAllText(yol) + "}").satirlar; // JsonUtility düz liste okuyamaz
    }
}
