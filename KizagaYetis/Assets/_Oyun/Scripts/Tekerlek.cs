using UnityEngine;

// Tek bir tekerleğin bilgisi ve görünüşü. Hareket kararını TekerlekGorevi verir.
public class Tekerlek : MonoBehaviour
{
    [SerializeField] private SpriteRenderer resim;
    [SerializeField] private Transform dolguCubugu;
    [SerializeField] private GameObject bittiIsareti; // sıkılınca görünen tik

    public bool YuvadaMi { get; private set; }
    public bool SikildiMi => sikilma >= 1f;

    private float sikilma; // 0 = gevşek, 1 = tamamen sıkıldı

    private void Awake()
    {
        GorunusuGuncelle();
    }

    public void YuvayaOtur(Vector2 yuvaKonumu)
    {
        transform.position = yuvaKonumu;
        YuvadaMi = true;
        GorunusuGuncelle();
    }

    public void Sik(float miktar)
    {
        sikilma = Mathf.Clamp01(sikilma + miktar);
        resim.transform.localRotation = Quaternion.Euler(0f, 0f, -720f * sikilma);
        GorunusuGuncelle();
    }

    private void GorunusuGuncelle()
    {
        dolguCubugu.parent.gameObject.SetActive(YuvadaMi && !SikildiMi);
        dolguCubugu.localScale = new Vector3(sikilma, 1f, 1f);
        bittiIsareti.SetActive(SikildiMi);
    }
}
