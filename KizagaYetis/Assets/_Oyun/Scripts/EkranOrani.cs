using UnityEngine;

// Görüntüyü her ekranda 16:9 tutar: ekran daha genişse yanlarda, daha darsa altta ve üstte koyu şerit kalır.
// Böylece oyun küçük ya da farklı oranlı ekranda kesilmez, sadece küçülür.
[RequireComponent(typeof(Camera))]
public class EkranOrani : MonoBehaviour
{
    public const float Oran = 16f / 9f;

    private Camera kamera;
    private int sonEn;
    private int sonBoy;

    private void Awake()
    {
        kamera = GetComponent<Camera>();
        Uygula();
    }

    private void Update()
    {
        if (Screen.width != sonEn || Screen.height != sonBoy) Uygula();
    }

    private void Uygula()
    {
        sonEn = Screen.width;
        sonBoy = Screen.height;
        kamera.rect = Hesapla(sonEn, sonBoy);
    }

    // Verilen ekranın içine sığan en büyük 16:9 alan (0-1 arası ölçüyle).
    public static Rect Hesapla(float en, float boy)
    {
        if (en <= 0f || boy <= 0f) return new Rect(0f, 0f, 1f, 1f);
        float fark = en / boy / Oran;
        if (fark > 1f) return new Rect((1f - 1f / fark) / 2f, 0f, 1f / fark, 1f);
        return new Rect(0f, (1f - fark) / 2f, 1f, fark);
    }
}
