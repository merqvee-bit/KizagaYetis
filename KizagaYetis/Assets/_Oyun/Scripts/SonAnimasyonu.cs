using System;
using UnityEngine;

// "Hediyeyi ver!" düğmesinden sonraki kısa son: kızak yerden kalkar, ayın önünden uçar, arkasında yıldız izi kalır.
// Sonunda Toyzz Shop logosu ve sözü çıkar, sonra sonuç ekranı gelir. Ekrana tıklamak atlar.
// Bütün hareket zamana bağlı bir hesaptır (Goster); testler istediği ana atlayıp görüntü alabilir.
public class SonAnimasyonu : MonoBehaviour
{
    [SerializeField] private float sure = 6f;
    [SerializeField] private float kalkis = 0.9f;  // kızak bu ana kadar yerde kıpırdanır
    [SerializeField] private float ucus = 3.4f;    // kalkıştan ekranın sağ üstünden çıkana kadar
    [SerializeField] private float yaziGelisi = 4.1f; // logo ve söz bu anda belirmeye başlar

    [Header("Parçalar (ölçüler arayüz pikseli, ekranın ortası 0,0)")]
    [SerializeField] private RectTransform kizak;   // içinde yıldız izi ve kızak resmi
    [SerializeField] private CanvasGroup iz;        // kızağın arkasındaki yıldız şeridi
    [SerializeField] private RectTransform izTaneleri; // arkada kalan parıltılar
    [SerializeField] private Sprite parilti;
    [SerializeField] private CanvasGroup kapanis;   // logo ve söz
    [SerializeField] private Vector2 baslangic = new Vector2(-620f, -150f);
    [SerializeField] private Vector2 egri = new Vector2(150f, -90f);  // yolu büken nokta
    [SerializeField] private Vector2 bitis = new Vector2(1350f, 720f);

    private const int TaneSayisi = 36;
    private const float TaneOmru = 1.5f;
    private Tane[] taneler;
    private Action bitince;

    public float Zaman { get; private set; }

    public void Oynat(Action bitince)
    {
        this.bitince = bitince;
        gameObject.SetActive(true);
        if (taneler == null)
        {
            taneler = new Tane[TaneSayisi];
            for (int i = 0; i < TaneSayisi; i++) taneler[i] = new Tane(izTaneleri, parilti, 0, false);
        }
        Zaman = 0f;
        Goster();
    }

    private void Update() => Ilerle(Time.deltaTime);

    public void Ilerle(float gecenSure)
    {
        Zaman += gecenSure;
        if (Zaman >= sure) Atla();
        else Goster();
    }

    // Ekranın tamamını örten görünmez düğme çağırır.
    public void Atla()
    {
        if (!gameObject.activeSelf) return;
        gameObject.SetActive(false);
        bitince?.Invoke();
    }

    // Uçuşun ilerlemesi: 0 yerde, 1 ekranın dışında. Yavaş kalkar, hızlanır.
    private float Ilerleme(float t)
    {
        float p = Mathf.Clamp01((t - kalkis) / ucus);
        return p * p * (3f - 2f * p) * 0.35f + p * p * 0.65f;
    }

    private Vector2 Yol(float u) => (1f - u) * (1f - u) * baslangic + 2f * u * (1f - u) * egri + u * u * bitis;

    private float Olcek(float u) => Mathf.Lerp(0.72f, 0.5f, u); // uzaklaştıkça küçülür

    private void Goster()
    {
        float u = Ilerleme(Zaman);
        Vector2 yer = Yol(u);
        if (Zaman < kalkis) yer.y += Mathf.Abs(Mathf.Sin(Zaman * 14f)) * 10f * (Zaman / kalkis); // kalkmadan önce zıplar
        Vector2 yon = Yol(Mathf.Min(u + 0.01f, 1f)) - Yol(Mathf.Max(u - 0.01f, 0f));
        float egim = u > 0f ? Mathf.Clamp(Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg, -5f, 22f) * Mathf.Clamp01(u * 6f) : 0f;
        kizak.anchoredPosition = yer;
        kizak.localRotation = Quaternion.Euler(0f, 0f, egim);
        float olcek = Olcek(u);
        kizak.localScale = new Vector3(olcek, olcek, 1f);
        iz.alpha = Mathf.Clamp01((Zaman - kalkis) / 0.6f);

        // Kızak uçarken arkasından sırayla parıltı düşer; her biri yavaşça aşağı süzülüp söner.
        for (int i = 0; i < taneler.Length; i++)
        {
            float dusme = kalkis + 0.2f + ucus * 0.95f * i / taneler.Length;
            float yas = Zaman - dusme;
            bool gorunur = yas >= 0f && yas < TaneOmru;
            taneler[i].yer.gameObject.SetActive(gorunur);
            if (!gorunur) continue;
            float du = Ilerleme(dusme);
            Vector2 arka = Yol(du) + new Vector2(-300f, -20f) * Olcek(du); // kızağın arkası
            float p = yas / TaneOmru;
            taneler[i].Yerlestir(arka + new Vector2(0f, -40f * yas) + new Vector2(i % 3 * 18f - 18f, i % 4 * 14f - 21f),
                (i % 2 == 0 ? 46f : 30f) * (1f - p * 0.6f), yas * 90f);
            taneler[i].Renk = new Color(1f, 1f, 1f, 1f - p * p);
        }

        float k = Mathf.Clamp01((Zaman - yaziGelisi) / 0.5f);
        kapanis.alpha = k;
        float pop = Mathf.Lerp(0.8f, 1f, k) + 0.08f * Mathf.Sin(k * Mathf.PI);
        kapanis.transform.localScale = new Vector3(pop, pop, 1f);
    }
}
