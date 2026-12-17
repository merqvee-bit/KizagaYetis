using UnityEngine;

// Yavaşça yağan kar. Taneler alanın üstünden girer, hafifçe sallanarak iner, alttan çıkınca yukarıdan yeniden girer.
// Odalarda taneler sadece pencere ve garaj kapısının gökyüzünde görünür (SpriteMask); çerçeve ve karakterler önde kalır.
public class KarYagisi : MonoBehaviour
{
    [SerializeField] private Sprite tane;
    [SerializeField] private int sayi = 50;
    [SerializeField] private Vector2 alan = new Vector2(19.2f, 10.8f); // ortası bu nesnenin yeri; arayüzde piksel, dünyada birim
    [SerializeField] private float enKucuk = 0.06f;
    [SerializeField] private float enBuyuk = 0.14f;
    [SerializeField] private float hiz = 0.6f; // saniyede düşüş, alanla aynı ölçüde (büyük tane biraz hızlı düşer)
    [SerializeField] private int sira; // dünyada çizim sırası
    [SerializeField] private bool maskeIcinde;

    // Oyunun zarından (UnityEngine.Random) ayrı; Noel Baba'nın süreleri değişmesin.
    private readonly System.Random zar = new System.Random();
    private Tane[] taneler;
    private Vector2[] yerler;
    private float[] boylar;
    private float[] fazlar;
    private float zaman;

    private float Zar(float enAz, float enCok) => Mathf.Lerp(enAz, enCok, (float)zar.NextDouble());

    private void Start()
    {
        taneler = new Tane[sayi];
        yerler = new Vector2[sayi];
        boylar = new float[sayi];
        fazlar = new float[sayi];
        for (int i = 0; i < sayi; i++)
        {
            taneler[i] = new Tane(transform, tane, sira, maskeIcinde);
            boylar[i] = Zar(enKucuk, enBuyuk);
            fazlar[i] = Zar(0f, 6.3f);
            yerler[i] = new Vector2(Zar(-alan.x, alan.x) / 2f, Zar(-alan.y, alan.y) / 2f); // başta her yere dağılmış
            taneler[i].Renk = new Color(1f, 1f, 1f, Zar(0.75f, 1f));
        }
        Ilerle(0f);
    }

    private void Update() => Ilerle(Time.deltaTime);

    public void Ilerle(float gecenSure)
    {
        if (taneler == null) return;
        zaman += gecenSure;
        for (int i = 0; i < taneler.Length; i++)
        {
            float boyOrani = boylar[i] / enBuyuk; // büyük (yakın) tane biraz daha hızlı
            yerler[i].y -= hiz * (0.6f + 0.6f * boyOrani) * gecenSure;
            if (yerler[i].y < -alan.y / 2f - enBuyuk)
            {
                yerler[i].y = alan.y / 2f + enBuyuk;
                yerler[i].x = Zar(-alan.x, alan.x) / 2f;
            }
            float salinim = Mathf.Sin(zaman * 1.3f + fazlar[i]) * enBuyuk * 1.2f;
            taneler[i].Yerlestir(yerler[i] + new Vector2(salinim, 0f), boylar[i], 0f);
        }
    }
}
