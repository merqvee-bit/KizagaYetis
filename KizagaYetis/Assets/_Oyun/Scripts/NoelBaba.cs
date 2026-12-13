using UnityEngine;

public enum NoelDurumu { ArkasiDonuk, Uyariyor, Bakiyor }

// Noel Baba sırayla üç durumda gezer: arkası dönük -> uyarı -> bakıyor -> tekrar arkası dönük.
public class NoelBaba : MonoBehaviour
{
    [Header("Süreler (saniye)")]
    [SerializeField] private float enAzDonukSure = 3f;
    [SerializeField] private float enCokDonukSure = 7f;
    [SerializeField] private float uyariSuresi = 1f;
    [SerializeField] private float enAzBakmaSuresi = 1.5f;
    [SerializeField] private float enCokBakmaSuresi = 3f;

    [Header("Görünüş")]
    [SerializeField] private GameObject yuz;
    [SerializeField] private GameObject unlem;

    public NoelDurumu Durum { get; private set; }
    public bool Bakiyor => Durum == NoelDurumu.Bakiyor;

    private float kalanSure;

    private void Awake()
    {
        DurumaGec(NoelDurumu.ArkasiDonuk);
    }

    // Her karede BolumYoneticisi çağırır.
    public void Ilerle(float gecenSure)
    {
        kalanSure -= gecenSure;
        if (kalanSure > 0f) return;

        if (Durum == NoelDurumu.ArkasiDonuk) DurumaGec(NoelDurumu.Uyariyor);
        else if (Durum == NoelDurumu.Uyariyor) DurumaGec(NoelDurumu.Bakiyor);
        else DurumaGec(NoelDurumu.ArkasiDonuk);
    }

    private void DurumaGec(NoelDurumu yeniDurum)
    {
        Durum = yeniDurum;

        if (yeniDurum == NoelDurumu.ArkasiDonuk) kalanSure = Random.Range(enAzDonukSure, enCokDonukSure);
        else if (yeniDurum == NoelDurumu.Uyariyor) kalanSure = uyariSuresi;
        else kalanSure = Random.Range(enAzBakmaSuresi, enCokBakmaSuresi);

        yuz.SetActive(yeniDurum == NoelDurumu.Bakiyor);
        unlem.SetActive(yeniDurum == NoelDurumu.Uyariyor);
    }
}
