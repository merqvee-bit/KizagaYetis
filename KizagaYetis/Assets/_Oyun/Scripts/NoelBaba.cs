using TMPro;
using UnityEngine;

public enum NoelDurumu { ArkasiDonuk, Uyariyor, Bakiyor, KurabiyeYiyor }

// Noel Baba sırayla üç durumda gezer: uzakta (arkası dönük) -> uyarı -> bakıyor -> tekrar uzakta.
// Görünüşü: uyarıda sağdan düz kayarak gelir, bakarken durur, sonra sağa kayıp çıkar. Sallanmaz, zıplamaz.
// Kurabiye verilince ne yapıyorsa bırakır: yerine gelir, gözlerini kapatıp kurabiyeyi yer, sonra gider.
public class NoelBaba : MonoBehaviour
{
    [Header("Süreler (saniye)")]
    [SerializeField] private float uyariSuresi = 2f;
    [SerializeField] private float enAzBakmaSuresi = 1.5f;
    [SerializeField] private float enCokBakmaSuresi = 3f;
    [SerializeField] private float kurabiyeSuresi = 5f;
    [SerializeField] private float yemeyeGelisSuresi = 1f;

    [Header("Görünüş")]
    [SerializeField] private Transform gorunus; // kayan resim; bu nesnenin yeri = durup baktığı yer
    [SerializeField] private GameObject unlem; // uyarının tamamı: "!" ve "Noel Baba geliyor!"
    [SerializeField] private Transform[] atanUyarilar; // uyarı boyunca büyüyüp küçülür ki göze çarpsın
    [SerializeField] private GameObject yemeBalonu; // "Afiyet olsun! 4"
    [SerializeField] private TMP_Text yemeYazisi;
    [SerializeField] private GameObject normalResim;
    [SerializeField] private GameObject yiyenResim; // yerken normalin yerine geçer; kurabiye çizimin içinde
    [SerializeField] private float disariX = 7f;      // ekranın sağ dışı, durduğu yere göre
    [SerializeField] private float cikisSuresi = 1.4f;

    public NoelDurumu Durum { get; private set; }
    public bool Bakiyor => Durum == NoelDurumu.Bakiyor;

    private float enAzAra = 3f; // bölüme göre değişir (BolumAyari)
    private float enCokAra = 7f;
    private float kalanSure;
    private float durumdaGecen;
    private float yemeyeGeldigiX;

    private void Awake()
    {
        DurumaGec(NoelDurumu.ArkasiDonuk);
        durumdaGecen = cikisSuresi; // oyun başında zaten dışarıda
        GorunusuGuncelle();
    }

    // Bölüm başlarken BolumYoneticisi verir: iki geliş arası kaç saniye.
    public void ArayiAyarla(float enAz, float enCok)
    {
        enAzAra = enAz;
        enCokAra = enCok;
        if (Durum == NoelDurumu.ArkasiDonuk) kalanSure = Random.Range(enAzAra, enCokAra);
    }

    // Her karede BolumYoneticisi çağırır.
    public void Ilerle(float gecenSure)
    {
        kalanSure -= gecenSure;
        durumdaGecen += gecenSure;
        if (kalanSure <= 0f)
        {
            if (Durum == NoelDurumu.ArkasiDonuk) DurumaGec(NoelDurumu.Uyariyor);
            else if (Durum == NoelDurumu.Uyariyor) DurumaGec(NoelDurumu.Bakiyor);
            else DurumaGec(NoelDurumu.ArkasiDonuk);
        }
        GorunusuGuncelle();
    }

    public void KurabiyeYe()
    {
        yemeyeGeldigiX = gorunus.gameObject.activeSelf ? gorunus.localPosition.x : disariX;
        DurumaGec(NoelDurumu.KurabiyeYiyor);
        GorunusuGuncelle();
    }

    private void DurumaGec(NoelDurumu yeniDurum)
    {
        Durum = yeniDurum;
        durumdaGecen = 0f;

        if (yeniDurum == NoelDurumu.ArkasiDonuk) kalanSure = Random.Range(enAzAra, enCokAra);
        else if (yeniDurum == NoelDurumu.Uyariyor) kalanSure = uyariSuresi;
        else if (yeniDurum == NoelDurumu.Bakiyor) kalanSure = Random.Range(enAzBakmaSuresi, enCokBakmaSuresi);
        else kalanSure = kurabiyeSuresi;

        unlem.SetActive(yeniDurum == NoelDurumu.Uyariyor);
        bool yiyor = yeniDurum == NoelDurumu.KurabiyeYiyor;
        yemeBalonu.SetActive(yiyor);
        normalResim.SetActive(!yiyor);
        yiyenResim.SetActive(yiyor);
        if (yeniDurum == NoelDurumu.Uyariyor) Sesler.NoelGeldi();
        else if (yeniDurum != NoelDurumu.Bakiyor) Sesler.NoelGitti(); // bakarken müziği sürer
        if (yiyor) Sesler.Cal(Ses.Kurabiye);
    }

    // Kural değil, sadece resim: nerede duruyor, hangi yöne bakıyor.
    private void GorunusuGuncelle()
    {
        float x = 0f;
        bool gorunur = true;
        bool sagaDonuk = false;

        if (Durum == NoelDurumu.Uyariyor)
        {
            x = YerineGelis(disariX, uyariSuresi);
            float boy = 1f + 0.09f * Mathf.Sin(durumdaGecen * 12f);
            foreach (Transform uyari in atanUyarilar) uyari.localScale = new Vector3(boy, boy, 1f);
        }
        else if (Durum == NoelDurumu.ArkasiDonuk)
        {
            float p = Mathf.Clamp01(durumdaGecen / cikisSuresi);
            x = Mathf.Lerp(0f, disariX, p * p);
            gorunur = p < 1f;
            sagaDonuk = true; // giderken sağa döner
        }
        else if (Durum == NoelDurumu.KurabiyeYiyor)
        {
            x = YerineGelis(yemeyeGeldigiX, yemeyeGelisSuresi);
            yemeYazisi.text = "Afiyet olsun! " + Mathf.CeilToInt(kalanSure);
        }

        gorunus.gameObject.SetActive(gorunur);
        gorunus.localPosition = new Vector3(x, 0f, 0f);
        gorunus.localScale = new Vector3(sagaDonuk ? -1f : 1f, 1f, 1f);
    }

    // Hızlı girer, yavaşlayarak durur.
    private float YerineGelis(float nereden, float sure)
    {
        float p = Mathf.Clamp01(durumdaGecen / sure);
        return Mathf.Lerp(nereden, 0f, 1f - (1f - p) * (1f - p));
    }
}
