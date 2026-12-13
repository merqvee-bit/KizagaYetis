using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bölümün hakemi: fareyi okur, süreyi ve hakları sayar, yakalanmaya ve bitişe karar verir.
public class BolumYoneticisi : MonoBehaviour
{
    [Header("Bölüm ayarları")]
    [SerializeField] private float bolumSuresi = 120f;
    [SerializeField] private int hakSayisi = 2;

    [Header("Sahnedeki parçalar")]
    [SerializeField] private NoelBaba noelBaba;
    [SerializeField] private TekerlekGorevi gorev;
    [SerializeField] private SpriteRenderer elf;
    [SerializeField] private Color elfCalisiyorRengi = new Color(0.35f, 0.75f, 0.45f);
    [SerializeField] private Color elfDonmusRengi = new Color(0.6f, 0.75f, 0.95f);

    [Header("Yazılar")]
    [SerializeField] private TMP_Text sureYazisi;
    [SerializeField] private TMP_Text hakYazisi;
    [SerializeField] private TMP_Text yakalandinYazisi;
    [SerializeField] private GameObject sonucPaneli;
    [SerializeField] private TMP_Text sonucYazisi;

    public float KalanSure { get; private set; }
    public int KalanHak { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Kazandi { get; private set; }

    private bool fareBasiliydi;
    private bool buBakistaYakalandi;

    private void Awake()
    {
        KalanSure = bolumSuresi;
        KalanHak = hakSayisi;
        sonucPaneli.SetActive(false);
        yakalandinYazisi.gameObject.SetActive(false);
        YazilariGuncelle();
    }

    private void Update()
    {
        Vector2 fare = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Ilerle(Time.deltaTime, Input.GetMouseButton(0), fare);
    }

    // Oyunun bir karesi. Sıra önemli: süre -> Noel Baba -> yakalanma ya da görev -> bitiş.
    public void Ilerle(float gecenSure, bool fareBasili, Vector2 fare)
    {
        if (BolumBitti) return;

        KalanSure = Mathf.Max(0f, KalanSure - gecenSure);
        noelBaba.Ilerle(gecenSure);

        if (noelBaba.Bakiyor)
        {
            gorev.Birak();
            if (fareBasili && !buBakistaYakalandi) Yakalan();
        }
        else
        {
            buBakistaYakalandi = false;
            GoreviOynat(gecenSure, fareBasili, fare);
        }
        fareBasiliydi = fareBasili;

        elf.color = noelBaba.Bakiyor ? elfDonmusRengi : elfCalisiyorRengi;
        yakalandinYazisi.gameObject.SetActive(buBakistaYakalandi);
        YazilariGuncelle();

        if (BolumBitti) return;
        if (gorev.Bitti) Bitir(true, "Yetiştin!");
        else if (KalanSure <= 0f) Bitir(false, "Süre doldu!");
    }

    private void GoreviOynat(float gecenSure, bool fareBasili, Vector2 fare)
    {
        if (!fareBasili)
        {
            gorev.Birak();
            return;
        }
        if (!fareBasiliydi) gorev.Bas(fare);
        gorev.Tut(fare, gecenSure);
    }

    // Aynı bakışta yalnız bir kez sayılır.
    private void Yakalan()
    {
        buBakistaYakalandi = true;
        if (KalanHak > 0) KalanHak--;
        else Bitir(false, "Noel Baba her şeyi gördü!");
    }

    private void Bitir(bool kazandi, string yazi)
    {
        BolumBitti = true;
        Kazandi = kazandi;
        sonucYazisi.text = yazi;
        sonucPaneli.SetActive(true);
    }

    private void YazilariGuncelle()
    {
        int saniye = Mathf.CeilToInt(KalanSure);
        sureYazisi.text = $"{saniye / 60}:{saniye % 60:00}";
        hakYazisi.text = $"Hak: {KalanHak}";
    }

    // Sonuç panelindeki düğme çağırır.
    public void YenidenBasla()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
