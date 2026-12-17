using UnityEngine;

// Ana menüdeki küçük, yavaş hareketler: uyuyan elf nefes alır, "Zzz" yukarı süzülüp söner.
// Noel Baba'nın göz bebeklerini GozHareketi oynatır. Sadece görünüş; oyuna karışmaz.
public class MenuCanlandirma : MonoBehaviour
{
    [Header("Elf (ayak ucundan büyür, tezgâhın arkasında kalır)")]
    [SerializeField] private Transform elf;
    [SerializeField] private float nefesSuresi = 3.4f; // bir nefes, saniye
    [SerializeField] private float nefesBuyuklugu = 0.012f; // boyun en çok %1,2 uzar

    [Header("Zzz")]
    [SerializeField] private SpriteRenderer zzz;
    [SerializeField] private float zzzSuresi = 3.2f;
    [SerializeField] private float zzzYukselme = 0.35f; // birim

    private Vector3 zzzYeri;
    private Vector3 zzzOlcegi; // çizimin kendi ölçüsü (BoyluResim verir)
    private float zaman;

    private void Awake()
    {
        if (zzz == null) return;
        zzzYeri = zzz.transform.localPosition;
        zzzOlcegi = zzz.transform.localScale;
    }

    private void Update() => Ilerle(Time.deltaTime);

    public void Ilerle(float gecenSure)
    {
        zaman += gecenSure;
        if (elf != null)
        {
            float nefes = (1f - Mathf.Cos(zaman / nefesSuresi * 2f * Mathf.PI)) / 2f; // 0 -> 1 -> 0
            elf.localScale = new Vector3(1f + nefesBuyuklugu * 0.4f * nefes, 1f + nefesBuyuklugu * nefes, 1f);
        }
        if (zzz != null)
        {
            float p = zaman / zzzSuresi % 1f; // 0'dan 1'e, sonra baştan
            zzz.transform.localPosition = zzzYeri + new Vector3(0.06f * Mathf.Sin(p * Mathf.PI * 2f), zzzYukselme * p, 0f);
            float olcek = 0.9f + 0.2f * p;
            zzz.transform.localScale = new Vector3(zzzOlcegi.x * olcek, zzzOlcegi.y * olcek, 1f);
            zzz.color = new Color(1f, 1f, 1f, Mathf.Clamp01(p / 0.2f) * Mathf.Clamp01((1f - p) / 0.45f)); // hızlı belirir, yavaş söner
        }
    }
}
