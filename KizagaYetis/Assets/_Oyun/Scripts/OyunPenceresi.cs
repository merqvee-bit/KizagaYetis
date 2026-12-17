using TMPro;
using UnityEngine;

// Yuvaya basınca ortada açılan sarı pencere. Hangi oyun açıksa adını, ipucunu ve parçalarını gösterir.
public class OyunPenceresi : MonoBehaviour
{
    // gorevler.ai ölçüsü: oyun alanı 900 x 500. Nesnenin ölçeği bunu ekranda 700 piksele indirir.
    private const float YariEn = 450f;
    private const float YariBoy = 250f;

    [SerializeField] private float bitinceBekleme = 1f;
    [SerializeField] private TMP_Text baslikYazisi;
    [SerializeField] private TMP_Text ipucuYazisi;
    [SerializeField] private GameObject bittiTiki;
    [SerializeField] private GameObject kapatDugmesi; // X; tıklanabilsin diye arayüz tuvalinde durur
    [SerializeField] private YildizPatlamasi patlama; // tik çıkınca çevresinde yıldızlar

    private float kapanmayaKalan;

    public Gorev Acik { get; private set; }

    public void Ac(Gorev gorev)
    {
        if (Acik != null && Acik != gorev) Birak();
        Acik = gorev;
        kapanmayaKalan = bitinceBekleme;
        gorev.gameObject.SetActive(true);
        baslikYazisi.text = gorev.Baslik;
        ipucuYazisi.text = gorev.Ipucu;
        bittiTiki.SetActive(false);
        gameObject.SetActive(true);
        kapatDugmesi.SetActive(true);
    }

    public void Kapat()
    {
        if (Acik != null) Birak();
        Acik = null;
        gameObject.SetActive(false);
        kapatDugmesi.SetActive(false);
    }

    // Yarım kalan oyun kaldığı yerde bekler.
    private void Birak()
    {
        Acik.Iptal();
        Acik.gameObject.SetActive(false);
    }

    // Oyun bitince tiki gösterir, kısa süre sonra kendi kapanır.
    public void Ilerle(float gecenSure)
    {
        if (Acik == null || !Acik.Bitti) return;
        if (!bittiTiki.activeSelf && patlama != null) patlama.Patlat();
        bittiTiki.SetActive(true);
        kapanmayaKalan -= gecenSure;
        if (kapanmayaKalan <= 0f) Kapat();
    }

    public Vector2 Yerel(Vector2 dunya) => transform.InverseTransformPoint(dunya);
    public Vector2 Dunya(Vector2 yerel) => transform.TransformPoint(yerel);

    public static bool Icinde(Vector2 yerel) => Mathf.Abs(yerel.x) <= YariEn && Mathf.Abs(yerel.y) <= YariBoy;

    // Sürüklenen parça pencerenin dışına çıkmasın.
    public static Vector2 IceriAl(Vector2 yerel) =>
        new Vector2(Mathf.Clamp(yerel.x, -YariEn + 40f, YariEn - 40f), Mathf.Clamp(yerel.y, -YariBoy + 40f, YariBoy - 40f));
}
