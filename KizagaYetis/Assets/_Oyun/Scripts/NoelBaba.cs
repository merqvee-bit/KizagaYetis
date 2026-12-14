using UnityEngine;

public enum NoelDurumu { ArkasiDonuk, Uyariyor, Bakiyor }

// Noel Baba sırayla üç durumda gezer: uzakta (arkası dönük) -> uyarı -> bakıyor -> tekrar uzakta.
// Görünüşü: uyarıda sağdan düz kayarak gelir, bakarken durur, sonra sağa kayıp çıkar. Sallanmaz, zıplamaz.
public class NoelBaba : MonoBehaviour
{
    [Header("Süreler (saniye)")]
    [SerializeField] private float enAzDonukSure = 3f;
    [SerializeField] private float enCokDonukSure = 7f;
    [SerializeField] private float uyariSuresi = 1f;
    [SerializeField] private float enAzBakmaSuresi = 1.5f;
    [SerializeField] private float enCokBakmaSuresi = 3f;

    [Header("Görünüş")]
    [SerializeField] private Transform gorunus; // kayan resim; bu nesnenin yeri = durup baktığı yer
    [SerializeField] private GameObject unlem;
    [SerializeField] private float disariX = 7f;      // ekranın sağ dışı, durduğu yere göre
    [SerializeField] private float cikisSuresi = 1.4f;

    public NoelDurumu Durum { get; private set; }
    public bool Bakiyor => Durum == NoelDurumu.Bakiyor;

    private float kalanSure;
    private float durumdaGecen;

    private void Awake()
    {
        DurumaGec(NoelDurumu.ArkasiDonuk);
        durumdaGecen = cikisSuresi; // oyun başında zaten dışarıda
        GorunusuGuncelle();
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

    private void DurumaGec(NoelDurumu yeniDurum)
    {
        Durum = yeniDurum;
        durumdaGecen = 0f;

        if (yeniDurum == NoelDurumu.ArkasiDonuk) kalanSure = Random.Range(enAzDonukSure, enCokDonukSure);
        else if (yeniDurum == NoelDurumu.Uyariyor) kalanSure = uyariSuresi;
        else kalanSure = Random.Range(enAzBakmaSuresi, enCokBakmaSuresi);

        unlem.SetActive(yeniDurum == NoelDurumu.Uyariyor);
    }

    // Kural değil, sadece resim: nerede duruyor, hangi yöne bakıyor.
    private void GorunusuGuncelle()
    {
        float x = 0f;
        bool gorunur = true;

        if (Durum == NoelDurumu.Uyariyor)
        {
            float p = Mathf.Clamp01(durumdaGecen / uyariSuresi);
            x = Mathf.Lerp(disariX, 0f, 1f - (1f - p) * (1f - p)); // hızlı girer, yavaşlayarak durur
        }
        else if (Durum == NoelDurumu.ArkasiDonuk)
        {
            float p = Mathf.Clamp01(durumdaGecen / cikisSuresi);
            x = Mathf.Lerp(0f, disariX, p * p);
            gorunur = p < 1f;
        }

        gorunus.gameObject.SetActive(gorunur);
        gorunus.localPosition = new Vector3(x, 0f, 0f);
        gorunus.localScale = new Vector3(Durum == NoelDurumu.ArkasiDonuk ? -1f : 1f, 1f, 1f); // giderken sağa döner
    }
}
