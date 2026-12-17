using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bölümün hakemi: fareyi okur, süreyi, hakları, seriyi ve skoru sayar, açık oyunu oynatır, yakalanmaya ve bitişe karar verir.
public class BolumYoneticisi : MonoBehaviour
{
    private const float KazancSuresi = 1.3f; // "+330" yazısı ekranda ne kadar kalır

    [Header("Bölüm ayarları (sayılar bu dosyanın içinde)")]
    [SerializeField] private BolumAyari ayar;

    [Header("Sahnedeki parçalar")]
    [SerializeField] private NoelBaba noelBaba;
    [SerializeField] private OyunPenceresi pencere;
    [SerializeField] private Gorev[] gorevler; // şeritteki yuva sırasıyla
    [SerializeField] private GozHareketi elfGozleri;
    [SerializeField] private GozHareketi noelGozleri;

    [Header("Arayüz")]
    [SerializeField] private TMP_Text sureYazisi;
    [SerializeField] private TMP_Text skorYazisi;
    [SerializeField] private GameObject seriKutusu; // seri yokken gizli
    [SerializeField] private TMP_Text seriYazisi;   // kutunun içinde: "Seri x1,2"
    [SerializeField] private TMP_Text kazancYazisi; // oyun bitince kısa süre "+330"
    [SerializeField] private Image[] canlar; // her hak bir çan
    [SerializeField] private Sprite canDolu;
    [SerializeField] private Sprite canSoluk;
    [SerializeField] private TMP_Text yakalandinYazisi;
    [SerializeField] private GameObject secYazisi; // "Soldan bir oyuncak seç!"; ilk oyun açılınca gider
    [SerializeField] private GameObject duraklatmaPaneli;
    [SerializeField] private HikayePaneli hikayePaneli;
    [SerializeField] private SonucEkrani sonucEkrani;
    [SerializeField] private RozetBildirimi rozetBildirimi;
    [SerializeField] private SonAnimasyonu sonAnimasyonu; // sadece son bölümde: hediyeden sonra kızak uçar

    [Header("Soldaki görev şeridi")]
    [SerializeField] private RectTransform[] gorevYuvalari;
    [SerializeField] private GameObject[] yuvaTikleri; // biten görevin yuvasını örter
    [SerializeField] private RectTransform seciliHalkasi;
    [SerializeField] private CanvasGroup kurabiyeResmi; // verilince soluklaşır
    [SerializeField] private TMP_Text kurabiyeSayisi;

    public float KalanSure { get; private set; }
    public int KalanHak { get; private set; }
    public int Skor { get; private set; }
    public int Seri { get; private set; }        // yakalanmadan art arda biten oyun sayısı
    public int Yakalanma { get; private set; }
    public bool KurabiyeVar { get; private set; } = true;
    public bool HikayeAcik { get; private set; } // hikâye karesi açıkken süre akmaz
    public bool Duraklatildi { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Kazandi { get; private set; }
    public Gorev AcikGorev => pencere.Acik;

    private bool Duruyor => BolumBitti || Duraklatildi || HikayeAcik;

    private readonly List<Rozet> yeniRozetler = new List<Rozet>();
    private SonucBilgisi sonuc;
    private int seriBonusu;
    private float kazancKalan;
    private bool fareBasiliydi;
    private bool bakiyordu;
    private bool buBakistaYakalandi;
    private bool basisArayuzde;
    private bool hepsiBitti;

    private void Awake()
    {
        KalanSure = ayar.sure;
        KalanHak = ayar.hak;
        noelBaba.ArayiAyarla(ayar.noelEnAzAra, ayar.noelEnCokAra);
        yakalandinYazisi.gameObject.SetActive(false);
        kazancYazisi.gameObject.SetActive(false);
        foreach (Gorev gorev in gorevler)
        {
            gorev.Hazirla();
            gorev.gameObject.SetActive(false);
        }
        pencere.Kapat(); // bölüm pencere kapalı başlar
        ArayuzuGuncelle();

        if (!Akis.HikayeyiAtla)
        {
            HikayeAcik = true;
            hikayePaneli.Ac(false, ayar.Baslik, ayar.hikaye, "Başla!", () => HikayeAcik = false);
        }
        Akis.HikayeyiAtla = false;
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
        if (Duruyor) return;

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

        Skor = seriBonusu;
        hepsiBitti = true;
        foreach (Gorev g in gorevler)
        {
            Skor += g.Puan;
            if (!g.Bitti) hepsiBitti = false;
        }
        pencere.Ilerle(gecenSure);

        elfGozleri.enabled = !noelBaba.Bakiyor; // donduğu sadece gözünün durmasından anlaşılır
        yakalandinYazisi.gameObject.SetActive(buBakistaYakalandi);
        kazancKalan -= gecenSure;
        if (kazancKalan <= 0f) kazancYazisi.gameObject.SetActive(false);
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
        bool bitmisti = gorev.Bitti;
        if (!bitmisti)
        {
            gorev.Gezin(fare);
            if (yeniBasis) gorev.Bas(fare);
            if (fareBasili) gorev.Tut(fare, gecenSure);
            else if (fareBasiliydi) gorev.Birak();
        }
        gorev.Ilerle(gecenSure);
        if (!bitmisti && gorev.Bitti) OyunBitti(gorev);
    }

    // Oyunun puanı serinin çarpanıyla büyür, sonra seri bir uzar.
    private void OyunBitti(Gorev gorev)
    {
        int bonus = Puanlama.SeriBonusu(gorev.Puan, Seri);
        seriBonusu += bonus;
        kazancYazisi.text = "+" + (gorev.Puan + bonus);
        kazancYazisi.gameObject.SetActive(true);
        kazancKalan = KazancSuresi;
        Sesler.Cal(Ses.Puan);
        Seri++;
    }

    // Şeritteki yuvalar çağırır: pencere o oyunla açılır. Yarım kalan oyun kaldığı yerde bekler.
    public void GorevAc(int no)
    {
        if (Duruyor || gorevler[no].Bitti) return;
        secYazisi.SetActive(false);
        pencere.Ac(gorevler[no]);
        ArayuzuGuncelle();
    }

    // Penceredeki X çağırır.
    public void PencereyiKapat()
    {
        if (Duruyor) return;
        pencere.Kapat();
        ArayuzuGuncelle();
    }

    // Şeridin altındaki kurabiye çağırır. Bölümde bir kez; Noel Baba bakarken bile verilebilir.
    public void KurabiyeVer()
    {
        if (Duruyor || hepsiBitti || !KurabiyeVar) return;
        KurabiyeVar = false;
        noelBaba.KurabiyeYe();
        ArayuzuGuncelle();
    }

    // Aynı bakışta yalnız bir kez sayılır.
    private void Yakalan()
    {
        buBakistaYakalandi = true;
        Yakalanma++;
        Seri = 0;
        if (KalanHak > 0)
        {
            KalanHak--;
            Sesler.Cal(Ses.Yakalandi);
        }
        else Bitir(false, "Yakalandın!");
    }

    private void Bitir(bool kazandi, string baslik)
    {
        BolumBitti = true;
        Sesler.NoelGitti();
        Kazandi = kazandi;
        secYazisi.SetActive(false);
        kazancYazisi.gameObject.SetActive(false);

        sonuc = new SonucBilgisi { bolum = ayar.no, kazandi = kazandi, baslik = baslik, seri = seriBonusu, oyuncaklar = Skor - seriBonusu };
        if (kazandi)
        {
            sonuc.sure = Puanlama.SureBonusu(KalanSure);
            sonuc.hak = KalanHak * Puanlama.HakPuani;
            Skor += sonuc.sure + sonuc.hak;
            Kayit.BolumuKaydet(ayar.no, Skor);
            if (Yakalanma == 0) RozetVer(Rozet.GorunmezElf);
            if (KalanSure >= Puanlama.HizliEllerSaniye) RozetVer(Rozet.HizliEller);
        }
        sonuc.bolumPuani = Skor;
        ArayuzuGuncelle();

        if (kazandi && ayar.no == Akis.BolumSayisi) hikayePaneli.Ac(true, "Son hediye", ayar.sonHikaye, "Hediyeyi ver!", HediyeyiVer);
        else SonucuGoster();
    }

    // Son karedeki düğme: elf son oyuncağı Noel Baba'ya verir, kızak uçar, sonra sonuç gelir.
    private void HediyeyiVer()
    {
        RozetVer(Rozet.PaylasanKalp);
        if (sonAnimasyonu != null) sonAnimasyonu.Oynat(SonucuGoster);
        else SonucuGoster();
    }

    private void RozetVer(Rozet rozet)
    {
        if (Kayit.RozetKazan(rozet)) yeniRozetler.Add(rozet);
    }

    private void SonucuGoster()
    {
        Sesler.Cal(Kazandi ? Ses.Seviye : Ses.Kaybetti);
        sonucEkrani.Ac(sonuc);
        rozetBildirimi.Goster(yeniRozetler);
    }

    private void ArayuzuGuncelle()
    {
        int saniye = Mathf.CeilToInt(KalanSure);
        sureYazisi.text = $"{saniye / 60}:{saniye % 60:00}";
        skorYazisi.text = Skor.ToString();
        seriKutusu.SetActive(Seri > 0);
        seriYazisi.text = "Seri " + Puanlama.CarpanYazisi(Seri); // sıradaki oyunun çarpanı
        for (int i = 0; i < canlar.Length; i++)
            canlar[i].sprite = i < KalanHak ? canDolu : canSoluk;
        kurabiyeResmi.alpha = KurabiyeVar ? 1f : 0.35f;
        kurabiyeSayisi.text = KurabiyeVar ? "x1" : "x0";

        seciliHalkasi.gameObject.SetActive(AcikGorev != null);
        for (int i = 0; i < gorevler.Length; i++)
        {
            yuvaTikleri[i].SetActive(gorevler[i].Bitti);
            if (gorevler[i] == AcikGorev) seciliHalkasi.anchoredPosition = gorevYuvalari[i].anchoredPosition;
        }
    }

    // Durdurma düğmesi ve duraklatma panelindeki "Devam et" çağırır.
    public void DuraklatDegistir()
    {
        if (BolumBitti || HikayeAcik) return;
        Duraklatildi = !Duraklatildi;
        duraklatmaPaneli.SetActive(Duraklatildi);
        Sesler.NoelDuraklat(Duraklatildi);
        noelGozleri.enabled = !Duraklatildi;
        elfGozleri.enabled = !Duraklatildi && !noelBaba.Bakiyor;
    }

    // Duraklatma panelindeki düğme çağırır.
    public void MenuyeDon() => Akis.MenuyeDon();
}
