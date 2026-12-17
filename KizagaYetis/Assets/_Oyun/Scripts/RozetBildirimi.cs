using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Yeni kazanılan rozetleri ekranın üstünde sırayla gösterir. Tıklamayı engellemez.
public class RozetBildirimi : MonoBehaviour
{
    private static readonly string[] Adlar = { "Görünmez Elf", "Hızlı Eller", "Paylaşan Kalp" };

    [SerializeField] private float gosterimSuresi = 2.5f; // rozet başına saniye
    [SerializeField] private float belirmeSuresi = 0.3f;
    [SerializeField] private GameObject[] ikonlar; // Rozet sırasıyla
    [SerializeField] private TMP_Text adYazisi;
    [SerializeField] private YildizPatlamasi patlama; // rozet ikonunun çevresinde

    private readonly Queue<Rozet> sira = new Queue<Rozet>();
    private float gecen;

    public static string Ad(Rozet rozet) => Adlar[(int)rozet];

    public void Goster(IEnumerable<Rozet> rozetler)
    {
        foreach (Rozet rozet in rozetler) sira.Enqueue(rozet);
        if (sira.Count == 0) return;
        gameObject.SetActive(true);
        Siradaki();
    }

    private void Siradaki()
    {
        Rozet rozet = sira.Dequeue();
        for (int i = 0; i < ikonlar.Length; i++) ikonlar[i].SetActive(i == (int)rozet);
        adYazisi.text = Ad(rozet);
        Sesler.Cal(Ses.Rozet);
        if (patlama != null) patlama.Patlat();
        gecen = 0f;
        Olcekle();
    }

    private void Update()
    {
        gecen += Time.deltaTime;
        Olcekle();
        if (gecen < gosterimSuresi) return;
        if (sira.Count > 0) Siradaki();
        else gameObject.SetActive(false);
    }

    // Küçükten büyüyerek belirir, hafif taşıp yerine oturur.
    private void Olcekle()
    {
        float p = Mathf.Clamp01(gecen / belirmeSuresi);
        float olcek = Mathf.Lerp(0.3f, 1f, p) + 0.15f * Mathf.Sin(p * Mathf.PI);
        transform.localScale = new Vector3(olcek, olcek, 1f);
    }
}
