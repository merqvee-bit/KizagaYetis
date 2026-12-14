using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölümün hakemi: fareyi okur, süreyi, hakları ve skoru sayar, açık oyunu oynatır, yakalanmaya ve bitişe karar verir.
public class BolumYoneticisi : MonoBehaviour
{
    [Header("Bölüm ayarları")]
    [SerializeField] private float bolumSuresi = 120f;
    [SerializeField] private int hakSayisi = 2;

    [Header("Sahnedeki parçalar")]
    [SerializeField] private NoelBaba noelBaba;
    [SerializeField] private OyunPenceresi pencere;
    [SerializeField] private Gorev[] gorevler; // şeritteki yuva sırasıyla
    [SerializeField] private GozHareketi elfGozleri;
    [SerializeField] private GozHareketi noelGozleri;

    [Header("Arayüz")]
    [SerializeField] private TMP_Text sureYazisi;
    [SerializeField] private TMP_Text skorYazisi;
    [SerializeField] private Image[] canlar; // her hak bir çan
    [SerializeField] private Sprite canDolu;
    [SerializeField] private Sprite canSoluk;
    [SerializeField] private TMP_Text yakalandinYazisi;
    [SerializeField] private GameObject secYazisi; // "Soldan bir oyuncak seç!"; ilk oyun açılınca gider
    [SerializeField] private GameObject duraklatmaPaneli;
    [SerializeField] private GameObject sonucPaneli;
    [SerializeField] private TMP_Text sonucYazisi;

    [Header("Soldaki görev şeridi")]
    [SerializeField] private RectTransform[] gorevYuvalari;
    [SerializeField] private GameObject[] yuvaTikleri; // biten görevin yuvasını örter
    [SerializeField] private RectTransform seciliHalkasi;

    public float KalanSure { get; private set; }
    public int KalanHak { get; private set; }
    public int Skor { get; private set; }
    public bool Duraklatildi { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Kazandi { get; private set; }
    public Gorev AcikGorev => pencere.Acik;

    private bool fareBasiliydi;
    private bool bakiyordu;
    private bool buBakistaYakalandi;
    private bool basisArayuzde;
    private bool hepsiBitti;

    private void Awake()
    {
        KalanSure = bolumSuresi;
        KalanHak = hakSayisi;
        sonucPaneli.SetActive(false);
        duraklatmaPaneli.SetActive(false);
        yakalandinYazisi.gameObject.SetActive(false);
        foreach (Gorev gorev in gorevler)
        {
            gorev.Hazirla();
            gorev.gameObject.SetActive(false);
        }
        pencere.Kapat(); // bölüm pencere kapalı başlar
        ArayuzuGuncelle();
    }

    private void Update()
    {
        // Düğmeye, X'e ya da şeride basmak oyun hareketi sayılmaz.
        bool yeniBasis = Input.GetMouseButtonDown(0);
        if (yeniBasis)
            basisArayuzde = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool basili = (Input.GetMouseButton(0) || yeniBasis) && !basisArayuzde; // çok kısa tıklama da kaçmasın

        Vector2 fare = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Ilerle(Time.deltaTime, basili, fare);
    }

    // Oyunun bir karesi. Sıra önemli: süre -> Noel Baba -> yakalanma ya da oyun -> bitiş.
    public void Ilerle(float gecenSure, bool fareBasili, Vector2 dunyaFare)
    {
        if (BolumBitti || Duraklatildi) return;

        if (!hepsiBitti) KalanSure = Mathf.Max(0f, KalanSure - gecenSure); // son tik görünürken süre dolup kaybettirmesin
        noelBaba.Ilerle(gecenSure);

        Vector2 fare = pencere.Yerel(dunyaFare);
        bool yeniBasis = fareBasili && !fareBasiliydi;
        if (noelBaba.Bakiyor)
        {
            if (AcikGorev != null) BakarkenKontrolEt(fareBasili, yeniBasis, fare);
        }
        else
        {
            buBakistaYakalandi = false;
            if (AcikGorev != null) GoreviOynat(AcikGorev, gecenSure, fareBasili, yeniBasis, fare);
        }
        bakiyordu = noelBaba.Bakiyor;
        fareBasiliydi = fareBasili;

        Skor = 0;
        hepsiBitti = true;
        foreach (Gorev g in gorevler)
        {
            Skor += g.Puan;
            if (!g.Bitti) hepsiBitti = false;
        }
        pencere.Ilerle(gecenSure);

        elfGozleri.enabled = !noelBaba.Bakiyor; // donduğu sadece gözünün durmasından anlaşılır
        yakalandinYazisi.gameObject.SetActive(buBakistaYakalandi);
        ArayuzuGuncelle();

        if (BolumBitti) return;
        if (hepsiBitti && AcikGorev == null) Bitir(true, "Yetiştin!");
        else if (!hepsiBitti && KalanSure <= 0f) Bitir(false, "Süre doldu!");
    }

    // Yakalanma = Noel Baba bakarken parça elde olması ya da oyunun çalışan bir parçasına basılması. Boş yer ceza değil.
    private void BakarkenKontrolEt(bool fareBasili, bool yeniBasis, Vector2 fare)
    {
        Gorev gorev = AcikGorev;
        bool oynuyor = fareBasili && (gorev.ParcaElde || (yeniBasis && gorev.ParcaMi(fare)));
        if (!bakiyordu) gorev.NoelBakti();
        if (oynuyor && !buBakistaYakalandi) Yakalan();
    }

    private void GoreviOynat(Gorev gorev, float gecenSure, bool fareBasili, bool yeniBasis, Vector2 fare)
    {
        if (!gorev.Bitti)
        {
            gorev.Gezin(fare);
            if (yeniBasis) gorev.Bas(fare);
            if (fareBasili) gorev.Tut(fare, gecenSure);
            else if (fareBasiliydi) gorev.Birak();
        }
        gorev.Ilerle(gecenSure);
    }

    // Şeritteki yuvalar çağırır: pencere o oyunla açılır. Yarım kalan oyun kaldığı yerde bekler.
    public void GorevAc(int no)
    {
        if (BolumBitti || Duraklatildi || gorevler[no].Bitti) return;
        secYazisi.SetActive(false);
        pencere.Ac(gorevler[no]);
        ArayuzuGuncelle();
    }

    // Penceredeki X çağırır.
    public void PencereyiKapat()
    {
        if (BolumBitti || Duraklatildi) return;
        pencere.Kapat();
        ArayuzuGuncelle();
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
        secYazisi.SetActive(false);
        sonucPaneli.SetActive(true);
    }

    private void ArayuzuGuncelle()
    {
        int saniye = Mathf.CeilToInt(KalanSure);
        sureYazisi.text = $"{saniye / 60}:{saniye % 60:00}";
        skorYazisi.text = Skor.ToString();
        for (int i = 0; i < canlar.Length; i++)
            canlar[i].sprite = i < KalanHak ? canDolu : canSoluk;

        seciliHalkasi.gameObject.SetActive(AcikGorev != null);
        for (int i = 0; i < gorevler.Length; i++)
        {
            yuvaTikleri[i].SetActive(gorevler[i].Bitti);
            if (gorevler[i] == AcikGorev) seciliHalkasi.anchoredPosition = gorevYuvalari[i].anchoredPosition;
        }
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
        Scene sahne = SceneManager.GetActiveScene();
#if UNITY_EDITOR
        // Geçici Deneme sahnesi build listesinde yok; editörde dosya yoluyla yüklenir.
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(sahne.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(sahne.buildIndex);
#endif
    }
}
