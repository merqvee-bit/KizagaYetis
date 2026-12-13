using UnityEngine;

// Tek bir tekerleğin bilgisi ve görünüşü. Hareket kararını TekerlekGorevi verir.
public class Tekerlek : MonoBehaviour
{
    [SerializeField] private SpriteRenderer resim;
    [SerializeField] private Transform dolguCubugu;
    [SerializeField] private Color bitmisRenk = new Color(0.35f, 0.8f, 0.55f);

    public bool YuvadaMi { get; private set; }
    public bool SikildiMi => sikilma >= 1f;

    private float sikilma; // 0 = gevşek, 1 = tamamen sıkıldı

    private void Awake()
    {
        CubuguGuncelle();
    }

    public void YuvayaOtur(Vector2 yuvaKonumu)
    {
        transform.position = yuvaKonumu;
        YuvadaMi = true;
        CubuguGuncelle();
    }

    public void Sik(float miktar)
    {
        sikilma = Mathf.Clamp01(sikilma + miktar);
        resim.transform.localRotation = Quaternion.Euler(0f, 0f, -720f * sikilma);
        if (SikildiMi) resim.color = bitmisRenk;
        CubuguGuncelle();
    }

    private void CubuguGuncelle()
    {
        dolguCubugu.parent.gameObject.SetActive(YuvadaMi && !SikildiMi);
        dolguCubugu.localScale = new Vector3(sikilma, 1f, 1f);
    }
}
