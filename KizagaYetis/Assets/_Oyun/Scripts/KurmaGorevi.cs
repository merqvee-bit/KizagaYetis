using UnityEngine;

// Oyuncağı kurma: anahtara basılı tutup saat yönünde daire çiz. Noel Baba bakınca yay yarım tur geri kaçar.
public class KurmaGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField] private float gerekenTur = 4f;
    [SerializeField] private float enCokHiz = 0.6f;     // yay serttir: anahtar saniyede en çok bu kadar tur döner
    [SerializeField] private float geriKacma = 0.5f;    // Noel Baba bakınca kaybedilen tur
    [SerializeField] private float tutmaYaricapi = 120f;

    private const float EnAzUzaklik = 12f;
    private const int DisSayisi = 8; // bir turda kaç "tık" duyulur

    private readonly BasiliTutma tutma = new BasiliTutma();
    private Parca anahtar;
    private DolumCubugu cubuk;

    public float Tur { get; private set; }
    public override float Ilerleme => Mathf.Min(1f, Tur / gerekenTur);
    public override bool Bitti => Tur >= gerekenTur;
    public override bool ParcaElde => tutma.Basili && !Bitti;
    public override bool ParcaMi(Vector2 fare) => !Bitti && Vector2.Distance(fare, anahtar.Yer) <= tutmaYaricapi;

    protected override void Kur()
    {
        anahtar = Koy("Anahtar", Svg(420, 420), new Vector2(130f, 68f), 44, Sekil.Kare, "#00000000");
        if (!CizimVar("Anahtar"))
        {
            foreach (int yon in new[] { -1, 1 })
            {
                SekilEkle(anahtar, Sekil.Daire, new Vector2(32f * yon, 0f), Vector2.one * 66f, "#FFD93F", 1);
                SekilEkle(anahtar, Sekil.Daire, new Vector2(32f * yon, 0f), Vector2.one * 26f, "#C07A0C", 2);
            }
        }

        // Dönüş yönünü gösteren, gittikçe büyüyen noktalar (saat yönünde). Çizimdeki ok Sus resminde hazır.
        Parca iz = BosParca("YonIzi", anahtar.Yer, Vector2.one, 43);
        for (int i = 0; i < 9 && !CizimVar("Anahtar"); i++)
        {
            float aci = (200f - i * 27f) * Mathf.Deg2Rad;
            SekilEkle(iz, Sekil.Daire, new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * 92f, Vector2.one * (8f + i * 2f), "#FFFFFF", 0);
        }

        Parca fare = Koy("Fare", Svg(500, 600), new Vector2(540f, 260f), 45, Sekil.Kare, "#00000000");
        if (!CizimVar("Fare"))
        {
            SekilEkle(fare, Sekil.Kare, new Vector2(-80f, 60f), new Vector2(20f, 170f), "#FFD93F", 0);
            SekilEkle(fare, Sekil.Daire, new Vector2(10f, -20f), new Vector2(420f, 170f), "#C9D3E6", 1);
            SekilEkle(fare, Sekil.Daire, new Vector2(70f, 60f), new Vector2(92f, 92f), "#C9D3E6", 2);
            SekilEkle(fare, Sekil.Daire, new Vector2(70f, 60f), new Vector2(54f, 54f), "#FF9FB0", 3);
            SekilEkle(fare, Sekil.Daire, new Vector2(155f, 0f), new Vector2(22f, 22f), "#2E1C45", 3);
            SekilEkle(fare, Sekil.Daire, new Vector2(222f, -25f), new Vector2(30f, 30f), "#FF5C7A", 3);
            foreach (int x in new[] { -105, 130 })
                SekilEkle(fare, Sekil.Daire, new Vector2(x, -98f), new Vector2(56f, 56f), "#4B3563", 3);
        }
        cubuk = new DolumCubugu(this, Svg(510, 768), 180f);
    }

    public override void Bas(Vector2 fare)
    {
        if (ParcaMi(fare)) tutma.Basla(fare);
    }

    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (!tutma.Basili || Bitti) return;
        float donus = tutma.Don(fare, anahtar.Yer, EnAzUzaklik) / 360f;
        TurDegistir(Mathf.Clamp(donus, 0f, enCokHiz * gecenSure)); // ters yöne çevirmek geri sarmaz
    }

    public override void Birak() => tutma.Birak();
    public override void Iptal() => tutma.Birak();

    public override void NoelBakti()
    {
        Iptal();
        if (!Bitti) TurDegistir(-geriKacma);
    }

    private void TurDegistir(float miktar)
    {
        int eskiDis = Mathf.FloorToInt(Tur * DisSayisi);
        Tur = Mathf.Clamp(Tur + miktar, 0f, gerekenTur);
        if (Mathf.FloorToInt(Tur * DisSayisi) > eskiDis) Sesler.Cal(Ses.Kurma);
        // Anahtar sapının çevresinde döner: önden bakınca daralıp genişler.
        anahtar.Kok.localScale = new Vector3(Mathf.Cos(Tur * 2f * Mathf.PI), 1f, 1f);
        cubuk.Doldur(Ilerleme);
    }
}
