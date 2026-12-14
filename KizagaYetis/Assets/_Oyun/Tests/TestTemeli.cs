#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Testlerin ortak araçları: sahneyi açar, sahte fareyle oynar, görüntü alır. Gerçek fare yerine Ilerle() çağrılır.
public abstract class TestTemeli
{
    protected const float Sure = 0.02f; // bir kare
    protected const string Bolum1 = "Assets/_Oyun/Scenes/Bolum1.unity";
    protected const string Bolum2 = "Assets/_Oyun/Scenes/Bolum2.unity";
    protected const string Bolum3 = "Assets/_Oyun/Scenes/Bolum3.unity";
    protected const string Menu = "Assets/_Oyun/Scenes/Menu.unity";

    protected BolumYoneticisi bolum;
    protected NoelBaba noel;
    protected OyunPenceresi pencere;

    // Testler ayrı bir kayıt kullanır; oyuncunun rozetleri ve skorları bozulmaz.
    [SetUp]
    public void KaydiAyir()
    {
        Kayit.OnEk = "Test_";
        Kayit.Sifirla();
    }

    [TearDown]
    public void KaydiGeriVer()
    {
        Kayit.Sifirla();
        Kayit.OnEk = "";
        Akis.HikayeyiAtla = false;
    }

    protected IEnumerator SahneAc(string yol, bool hikaye = false)
    {
        UnityEngine.Random.InitState(7);
        Akis.HikayeyiAtla = !hikaye;
        EditorSceneManager.LoadSceneInPlayMode(yol, new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        if (yol != Menu) SahneyiBul();
    }

    // Düğmenin açtığı sahne yüklensin diye iki kare bekler.
    protected IEnumerator GecisiBekle(string beklenenSahne)
    {
        yield return null;
        yield return null;
        Assert.AreEqual(beklenenSahne, SceneManager.GetActiveScene().name);
        if (beklenenSahne != "Menu") SahneyiBul();
    }

    // Beş oyunu da bitirir; Noel Baba hiç gelmez.
    protected void HepsiniBitir()
    {
        NoelGelmesin();
        foreach (Gorev gorev in Oyunlar())
        {
            Ac(gorev.name);
            OynaBitir(gorev);
            Bekle(1.2f);
        }
    }

    protected Gorev[] Oyunlar() => pencere.transform.Find("Icerik").GetComponentsInChildren<Gorev>(true);

    protected void SahneyiBul()
    {
        bolum = UnityEngine.Object.FindAnyObjectByType<BolumYoneticisi>();
        noel = UnityEngine.Object.FindAnyObjectByType<NoelBaba>();
        pencere = UnityEngine.Object.FindAnyObjectByType<OyunPenceresi>(FindObjectsInactive.Include);
        bolum.enabled = false; // gerçek fareyi okumasın
    }

    protected static void Tikla(string ad) => GameObject.Find(ad).GetComponent<Button>().onClick.Invoke();

    protected Gorev Gorevi(string ad) => pencere.transform.Find("Icerik/" + ad).GetComponent<Gorev>();

    // O oyunun şeritteki yuvasına basar.
    protected Gorev Ac(string ad)
    {
        Gorev gorev = Gorevi(ad);
        Tikla("GorevYuvasi" + (gorev.transform.GetSiblingIndex() + 1));
        Assert.AreSame(gorev, bolum.AcikGorev);
        return gorev;
    }

    // --- Noel Baba ---

    private void NoelSuresi(float sure) =>
        typeof(NoelBaba).GetField("kalanSure", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(noel, sure);

    protected void NoelGelmesin() => NoelSuresi(99999f);

    protected void DurumaKadar(NoelDurumu durum, bool basili = false, Vector2 yerel = default)
    {
        if (noel.Durum == NoelDurumu.ArkasiDonuk && durum != NoelDurumu.ArkasiDonuk) NoelSuresi(0.1f);
        for (int i = 0; i < 2000 && noel.Durum != durum; i++) bolum.Ilerle(Sure, basili, pencere.Dunya(yerel));
        if (bolum.BolumBitti) return; // beklerken bölüm bittiyse Noel Baba olduğu yerde kalır
        Assert.AreEqual(durum, noel.Durum);
    }

    // Noel Baba gelir, bakar, gider; bir daha gelmez.
    protected void BakipGitsin(bool basili = false, Vector2 yerel = default)
    {
        DurumaKadar(NoelDurumu.Bakiyor, basili, yerel);
        DurumaKadar(NoelDurumu.ArkasiDonuk);
        NoelGelmesin();
    }

    // --- Sahte fare (konumlar pencerenin ortasına göre) ---

    // Bir kare oynar. Noel Baba geldiyse fareyi bırakıp gitmesini bekler ve "kesildi" anlamında false döner.
    protected bool Kare(bool basili, Vector2 yerel)
    {
        if (bolum.BolumBitti) return false; // artık kimse gelip gitmez
        if (noel.Durum != NoelDurumu.ArkasiDonuk)
        {
            DurumaKadar(NoelDurumu.ArkasiDonuk, false, yerel);
            return false;
        }
        bolum.Ilerle(Sure, basili, pencere.Dunya(yerel));
        return true;
    }

    protected void Bekle(float sure)
    {
        for (float t = 0f; t < sure; t += Sure) Kare(false, new Vector2(440f, -240f));
    }

    protected bool TikVer(Vector2 yerel) => Kare(false, yerel) && Kare(true, yerel) && Kare(false, yerel);

    protected bool Surukle(Vector2 nereden, Vector2 nereye)
    {
        if (!Kare(false, nereden) || !Kare(true, nereden)) return false;
        for (Vector2 fare = nereden; fare != nereye;)
        {
            fare = Vector2.MoveTowards(fare, nereye, 14f); // saniyede 700 birim
            if (!Kare(true, fare)) return false;
        }
        return Kare(false, nereye);
    }

    protected static Transform Parcasi(Gorev gorev, string ad) => gorev.transform.Find(ad);
    protected static Vector2 Yeri(Gorev gorev, string ad) => Parcasi(gorev, ad).localPosition;
    protected static bool Gorunur(Gorev gorev, string ad) => Parcasi(gorev, ad).gameObject.activeSelf;

    // --- Her oyunu oynayan robotlar. Her çağrı bir hareket yapar; oyun bitene kadar tekrarlanır. ---

    protected void OynaBitir(Gorev gorev, Action ortadaYap = null)
    {
        float sure = 0f, onceki = bolum.KalanSure;
        for (int hareket = 0; hareket < 600 && !gorev.Bitti; hareket++)
        {
            HareketYap(gorev);
            sure += onceki - bolum.KalanSure;
            onceki = bolum.KalanSure;
            if (ortadaYap != null && gorev.Ilerleme >= 0.4f && !gorev.Bitti)
            {
                Kare(false, new Vector2(60f, 20f));
                ortadaYap();
                ortadaYap = null;
            }
        }
        Assert.IsTrue(gorev.Bitti, gorev.name + " bitmedi, ilerleme " + gorev.Ilerleme);
        Assert.AreEqual(300, gorev.Puan, gorev.name + " bitince 300 puan vermeli");
        Debug.Log("ROBOT_SURESI " + gorev.name + " " + sure.ToString("0.0") + " sn");
    }

    private int boyamaSirasi;

    protected void HareketYap(Gorev gorev)
    {
        switch (gorev)
        {
            case DikmeGorevi _:
                int nokta = 1;
                while (!Gorunur(gorev, "Nokta" + nokta)) nokta++;
                Surukle(Yeri(gorev, "Nokta" + nokta), Yeri(gorev, "Nokta" + (nokta + 1)));
                break;

            case BoyamaGorevi _:
                float y = -190f + 18f * (boyamaSirasi++ % 23); // her harekette bir yatay çizgi
                Surukle(new Vector2(-150f, y), new Vector2(150f, y));
                break;

            case PaketlemeGorevi _:
                for (int i = 1; i <= 4; i++)
                    if (Gorunur(gorev, "Kapak" + i)) { TikVer(Yeri(gorev, "Kapak" + i)); return; }
                if (Gorunur(gorev, "FiyonkYeri")) Surukle(Yeri(gorev, "Fiyonk"), Yeri(gorev, "FiyonkYeri"));
                else Bekle(0.1f); // yeni kutu geliyor
                break;

            case RobotPiliGorevi robot:
                for (int i = 1; i <= 2; i++)
                {
                    Transform pil = Parcasi(gorev, "Pil" + i);
                    if (Vector2.Distance(pil.localPosition, Yeri(gorev, "PilYuvasi" + i)) < 1f) continue; // takılı
                    if (Mathf.Abs(Mathf.DeltaAngle(pil.localEulerAngles.z, robot.GerekenAci)) > 1f) TikVer(pil.localPosition);
                    else Surukle(pil.localPosition, Yeri(gorev, "PilYuvasi" + i));
                    return;
                }
                Bekle(0.1f); // yeni robot geliyor
                break;

            case TrenGorevi _:
                int vagon = 1;
                while (!Gorunur(gorev, "Yuva" + vagon)) vagon++;
                Surukle(Yeri(gorev, "Vagon" + vagon), Yeri(gorev, "Yuva" + vagon));
                break;

            case PamukGorevi pamuk:
                Vector2 ayi = Yeri(gorev, "Ayi");
                if (!Kare(false, ayi)) return;
                while (pamuk.Doluluk < 0.62f)
                    if (!Kare(true, ayi)) return;
                Kare(false, ayi);
                break;

            case KsilofonGorevi ksilofon:
                if (ksilofon.Gosteriyor) Bekle(0.1f);
                else TikVer(Yeri(gorev, "Cubuk" + (ksilofon.BeklenenCubuk + 1)));
                break;

            case KurmaGorevi _:
                Vector2 merkez = Yeri(gorev, "Anahtar");
                for (int i = 0; i < 100 && !gorev.Bitti; i++)
                {
                    float aci = -i * 8f * Mathf.Deg2Rad; // saat yönünde
                    if (!Kare(true, merkez + new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * 70f)) return;
                }
                Kare(false, merkez);
                break;

            case KizakParlatmaGorevi _:
                int leke = 1;
                while (!Gorunur(gorev, "Leke" + leke)) leke++;
                Vector2 yer = Yeri(gorev, "Leke" + leke);
                for (int i = 0; i < 100 && Gorunur(gorev, "Leke" + leke); i++)
                    if (!Kare(true, yer + new Vector2(Mathf.PingPong(i * 12f, 80f) - 40f, 0f))) return;
                Kare(false, yer);
                break;
        }
    }

    // Gerçek fare bu noktaya bassa hangi arayüz nesnesi tıklanır; arayüz yoksa null.
    protected static string Alttaki(Vector3 dunya)
    {
        var olay = new PointerEventData(EventSystem.current) { position = Camera.main.WorldToScreenPoint(dunya) };
        var bulunan = new List<RaycastResult>();
        EventSystem.current.RaycastAll(olay, bulunan);
        return bulunan.Count == 0 ? null : bulunan[0].gameObject.name;
    }

    // --- Görüntü ---

    protected static void Goruntu(string ad, int en = 1920, int boy = 1080)
    {
        Camera kamera = Camera.main;
        Rect eskiAlan = kamera.rect;
        var hedef = new RenderTexture(en, boy, 24);
        kamera.rect = new Rect(0f, 0f, 1f, 1f);
        kamera.targetTexture = hedef;
        Canvas.ForceUpdateCanvases();
        UnityEngine.Rendering.SortingGroup.UpdateAllSortingGroups(); // kare bitmeden görüntü alınıyor; katmanları elle yenile
        kamera.Render();
        RenderTexture.active = hedef;
        var doku = new Texture2D(en, boy, TextureFormat.RGB24, false);
        doku.ReadPixels(new Rect(0, 0, en, boy), 0, 0);
        RenderTexture.active = null;
        kamera.targetTexture = null;
        kamera.rect = eskiAlan;
        Directory.CreateDirectory("Logs/Goruntu");
        File.WriteAllBytes("Logs/Goruntu/" + ad + ".png", doku.EncodeToPNG());
        UnityEngine.Object.Destroy(doku);
        UnityEngine.Object.Destroy(hedef);
    }
}
#endif
