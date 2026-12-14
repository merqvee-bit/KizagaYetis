using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölümün hakemi: fareyi okur, süreyi, hakları ve skoru sayar, seçili görevi oynatır, yakalanmaya ve bitişe karar verir.
public class BolumYoneticisi : MonoBehaviour
{
    [Header("Bölüm ayarları")]
    [SerializeField] private float bolumSuresi = 120f;
    [SerializeField] private int hakSayisi = 2;

    [Header("Sahnedeki parçalar")]
    [SerializeField] private NoelBaba noelBaba;
    [SerializeField] private Gorev[] gorevler; // paneldeki yuva sırasıyla; kodu henüz yazılmamış görevin yeri boş
    [SerializeField] private SpriteRenderer[] elfParcalari;
    [SerializeField] private Color elfCalisiyorRengi = Color.white;
    [SerializeField] private Color elfDonmusRengi = new Color(0.7f, 0.82f, 1f);
    [SerializeField] private GozHareketi elfGozleri;
    [SerializeField] private GozHareketi noelGozleri;

    [Header("Arayüz")]
    [SerializeField] private TMP_Text sureYazisi;
    [SerializeField] private TMP_Text skorYazisi;
    [SerializeField] private Image[] canlar; // her hak bir çan
    [SerializeField] private Sprite canDolu;
    [SerializeField] private Sprite canSoluk;
    [SerializeField] private TMP_Text yakalandinYazisi;
    [SerializeField] private GameObject duraklatmaPaneli;
    [SerializeField] private GameObject sonucPaneli;
    [SerializeField] private TMP_Text sonucYazisi;

    [Header("Sağdaki görev şeridi")]
    [SerializeField] private RectTransform[] gorevYuvalari;
    [SerializeField] private GameObject[] yuvaTikleri; // biten görevin yuvasını örter
    [SerializeField] private RectTransform seciliHalkasi;
    [SerializeField] private GameObject yakindaYazisi;

    public float KalanSure { get; private set; }
    public int KalanHak { get; private set; }
    public int Skor { get; private set; }
    public int SeciliGorev { get; private set; }
    public bool Duraklatildi { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Kazandi { get; private set; }

    private bool fareBasiliydi;
    private bool buBakistaYakalandi;
    private bool basisArayuzde;

    private void Awake()
    {
        KalanSure = bolumSuresi;
        KalanHak = hakSayisi;
        sonucPaneli.SetActive(false);
        duraklatmaPaneli.SetActive(false);
        yakalandinYazisi.gameObject.SetActive(false);
        GorevSec(0);
        ArayuzuGuncelle();
    }

    private void Update()
    {
        // Düğmeye ya da şeride basmak görev hareketi sayılmaz; yoksa Noel Baba bakarken düğmeye basan yakalanırdı.
        if (Input.GetMouseButtonDown(0))
            basisArayuzde = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool basili = Input.GetMouseButton(0) && !basisArayuzde;

        Vector2 fare = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Ilerle(Time.deltaTime, basili, fare);
    }

    // Oyunun bir karesi. Sıra önemli: süre -> Noel Baba -> yakalanma ya da görev -> bitiş.
    public void Ilerle(float gecenSure, bool fareBasili, Vector2 fare)
    {
        if (BolumBitti || Duraklatildi) return;

        KalanSure = Mathf.Max(0f, KalanSure - gecenSure);
        noelBaba.Ilerle(gecenSure);

        Gorev gorev = gorevler[SeciliGorev]; // "yakında" yuvası seçiliyse boş
        if (noelBaba.Bakiyor)
        {
            if (gorev != null) gorev.Birak();
            if (fareBasili && !buBakistaYakalandi) Yakalan();
        }
        else
        {
            buBakistaYakalandi = false;
            if (gorev != null) GoreviOynat(gorev, gecenSure, fareBasili, fare);
        }
        fareBasiliydi = fareBasili;

        Skor = 0;
        bool hepsiBitti = true;
        foreach (Gorev g in gorevler)
        {
            if (g == null) continue;
            Skor += g.Puan;
            if (!g.Bitti) hepsiBitti = false;
        }

        foreach (SpriteRenderer parca in elfParcalari)
            parca.color = noelBaba.Bakiyor ? elfDonmusRengi : elfCalisiyorRengi;
        elfGozleri.enabled = !noelBaba.Bakiyor; // donmuş oyuncak gözünü oynatmaz
        yakalandinYazisi.gameObject.SetActive(buBakistaYakalandi);
        ArayuzuGuncelle();

        if (BolumBitti) return;
        if (hepsiBitti) Bitir(true, "Yetiştin!");
        else if (KalanSure <= 0f) Bitir(false, "Süre doldu!");
    }

    private void GoreviOynat(Gorev gorev, float gecenSure, bool fareBasili, Vector2 fare)
    {
        if (!fareBasili)
        {
            gorev.Birak();
            return;
        }
        if (!fareBasiliydi) gorev.Bas(fare);
        gorev.Tut(fare, gecenSure);
    }

    // Şeritteki yuvalar çağırır: o görevi açar, diğerlerini gizler. Gizlenen görev kaldığı yerde bekler.
    public void GorevSec(int no)
    {
        if (BolumBitti || Duraklatildi) return;

        Gorev eski = gorevler[SeciliGorev];
        if (eski != null) eski.Birak();

        SeciliGorev = no;
        for (int i = 0; i < gorevler.Length; i++)
            if (gorevler[i] != null) gorevler[i].gameObject.SetActive(i == no);
        yakindaYazisi.SetActive(gorevler[no] == null);
        seciliHalkasi.anchoredPosition = gorevYuvalari[no].anchoredPosition;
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
        sonucYazisi.text = yazi + "\nSkor: " + Skor;
        sonucPaneli.SetActive(true);
    }

    private void ArayuzuGuncelle()
    {
        int saniye = Mathf.CeilToInt(KalanSure);
        sureYazisi.text = $"{saniye / 60}:{saniye % 60:00}";
        skorYazisi.text = Skor.ToString();
        for (int i = 0; i < canlar.Length; i++)
            canlar[i].sprite = i < KalanHak ? canDolu : canSoluk;
        for (int i = 0; i < yuvaTikleri.Length; i++)
            yuvaTikleri[i].SetActive(gorevler[i] != null && gorevler[i].Bitti);
    }

    // Durdurma düğmesi çağırır: bir basış durdurur, ikincisi devam ettirir.
    public void DuraklatDegistir()
    {
        if (BolumBitti) return;
        Duraklatildi = !Duraklatildi;
        duraklatmaPaneli.SetActive(Duraklatildi);
        noelGozleri.enabled = !Duraklatildi;
        elfGozleri.enabled = !Duraklatildi && !noelBaba.Bakiyor;
    }

    // Sonuç panelindeki düğme çağırır.
    public void YenidenBasla()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
