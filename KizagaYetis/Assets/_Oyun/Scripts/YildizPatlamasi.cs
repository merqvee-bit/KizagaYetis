using UnityEngine;

// Ortadan dışarı saçılan yıldızlar: oyun bitince tikin çevresinde, rozet ve bölüm sonunda daha büyüğü.
// Patlat() her çağrıldığında baştan oynar. Sadece görünüş; oyuna karışmaz.
public class YildizPatlamasi : MonoBehaviour
{
    [SerializeField] private Sprite[] sekiller; // sırayla kullanılır (yıldız, parıltı)
    [SerializeField] private Color[] renkler;
    [SerializeField] private int sayi = 12;
    [SerializeField] private float uzaklik = 200f; // yıldızların gittiği en uzak yer; arayüzde piksel, dünyada üst nesnenin ölçüsü
    [SerializeField] private float boy = 40f;
    [SerializeField] private float sure = 0.9f;
    [SerializeField] private int sira; // dünyada çizim sırası

    private readonly System.Random zar = new System.Random(); // oyunun zarına dokunmaz
    private Tane[] taneler;
    private Vector2[] yonler;
    private float[] uzakliklar;
    private float[] donusler;
    private float zaman;

    public bool Oynuyor => taneler != null && zaman < sure;

    private float Zar(float enAz, float enCok) => Mathf.Lerp(enAz, enCok, (float)zar.NextDouble());

    public void Patlat()
    {
        gameObject.SetActive(true);
        if (taneler == null)
        {
            taneler = new Tane[sayi];
            yonler = new Vector2[sayi];
            uzakliklar = new float[sayi];
            donusler = new float[sayi];
            for (int i = 0; i < sayi; i++)
            {
                taneler[i] = new Tane(transform, sekiller[i % sekiller.Length], sira, false);
                taneler[i].Renk = renkler[i % renkler.Length];
            }
        }
        for (int i = 0; i < sayi; i++)
        {
            float aci = (i + Zar(-0.35f, 0.35f)) / sayi * 2f * Mathf.PI; // çevreye eşit dağılır, biraz karışık
            yonler[i] = new Vector2(Mathf.Cos(aci), Mathf.Sin(aci));
            uzakliklar[i] = uzaklik * Zar(0.6f, 1f);
            donusler[i] = Zar(-240f, 240f);
            taneler[i].yer.gameObject.SetActive(true);
        }
        zaman = 0f;
        Ilerle(0f);
    }

    private void Update() => Ilerle(Time.deltaTime);

    public void Ilerle(float gecenSure)
    {
        if (taneler == null) return;
        zaman += gecenSure;
        float p = Mathf.Clamp01(zaman / sure);
        float acilma = 1f - (1f - p) * (1f - p) * (1f - p); // hızlı çıkar, yavaşlar
        float buyukluk = p < 0.25f ? p / 0.25f : 1f - (p - 0.25f) / 0.75f; // önce büyür, sonra küçülerek söner
        for (int i = 0; i < taneler.Length; i++)
        {
            taneler[i].Yerlestir(yonler[i] * uzakliklar[i] * acilma, boy * buyukluk * (i % 2 == 0 ? 1f : 0.7f), donusler[i] * zaman);
            if (p >= 1f) taneler[i].yer.gameObject.SetActive(false);
        }
    }
}
