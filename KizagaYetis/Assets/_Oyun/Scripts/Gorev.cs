using TMPro;
using UnityEngine;

// Bütün mini oyunların ortak kalıbı. BolumYoneticisi fareyi sadece açık oyuna iletir.
// Fare konumu pencerenin ortasına göre, gorevler.ai ölçüsüyle gelir (pencere 900 x 500, y yukarı artar).
public abstract class Gorev : MonoBehaviour
{
    private const float TitremeSuresi = 0.3f;

    [Header("Pencerede görünen yazılar")]
    [SerializeField] private string baslik;
    [SerializeField] private string ipucu;

    [Header("Puan")]
    [SerializeField] private int tamPuan = 300;

    [Header("Çizimler (sahne kurucu doldurur, elle değiştirme)")]
    [SerializeField] private GorevCizimi[] cizimler = new GorevCizimi[0];
    [SerializeField] private TemelSekiller sekiller;

    private float enCokIlerleme;
    private float titreme;
    private bool hazir;

    public string Baslik => baslik;
    public string Ipucu => ipucu;

    // Yay geri kaçsa bile kazanılan puan düşmez.
    public int Puan => Mathf.RoundToInt(tamPuan * enCokIlerleme);

    public abstract bool Bitti { get; }
    public abstract float Ilerleme { get; }         // 0 = başlamadı, 1 = bitti
    public abstract bool ParcaElde { get; }         // oyuncu şu an bir parçayı tutuyor mu (yakalanma kuralı buna bakar)
    public abstract bool ParcaMi(Vector2 fare);     // burası oyunun çalışan bir parçası mı (yakalanma kuralı buna bakar)

    public abstract void Bas(Vector2 fare);                    // fareye basıldığı an
    public virtual void Tut(Vector2 fare, float gecenSure) { } // basılı tutulurken her karede
    public virtual void Birak() { }                            // oyuncu fareyi bırakınca
    public abstract void Iptal();                              // elindekini etkisiz bırak: pencere kapandı ya da Noel Baba baktı
    public virtual void Gezin(Vector2 fare) { }                // fare pencerede gezerken (iğne, fırça, tokmak)
    public virtual void NoelBakti() => Iptal();                // bakışın başladığı an, bir kez

    protected abstract void Kur();                  // parçaları yerleştir
    protected virtual void HerKare(float gecenSure) { }

    // Bölüm başlarken bir kez. Parçalar burada üretilir; bu yüzden Inspector'daki sayılar hemen işe yarar.
    public void Hazirla()
    {
        if (hazir) return;
        hazir = true;
        Kur();
        SusleriKoy();
    }

    // Noel Baba bakmıyorken, pencere açıkken her karede.
    public void Ilerle(float gecenSure)
    {
        HerKare(gecenSure);
        enCokIlerleme = Bitti ? 1f : Mathf.Max(enCokIlerleme, Ilerleme);
        titreme = Mathf.Max(0f, titreme - gecenSure);
        transform.localPosition = new Vector3(Mathf.Sin(titreme * 60f) * 14f * titreme / TitremeSuresi, 0f, 0f);
    }

    // Yanlış hareket: ceza yok, oyun kısa süre titrer ve "olmadı" sesi çıkar.
    protected void Olmadi()
    {
        titreme = TitremeSuresi;
        Sesler.Cal(Ses.Olmadi);
    }

    // --- Parça yerleştirme yardımcıları ---

    // gorevler_kaynak.svg'deki yer -> pencerenin ortasına göre yer.
    protected static Vector2 Svg(float x, float y) => new Vector2(x - 500f, 550f - y);

    protected static Color Renk(string kod)
    {
        ColorUtility.TryParseHtmlString(kod, out Color renk);
        return renk;
    }

    private GorevCizimi Bul(string ad)
    {
        foreach (GorevCizimi cizim in cizimler)
            if (cizim.ad == ad && cizim.resim != null) return cizim;
        return null;
    }

    protected bool CizimVar(string ad) => Bul(ad) != null;
    protected Texture2D CizimDokusu(string ad) => Bul(ad).resim.texture;

    // Tek duran parça: çizimi ve Yerlesim.json'da yeri varsa oradan, yoksa verilen yer ve boyla.
    protected Parca Koy(string ad, Vector2 yer, Vector2 boyut, int sira, Sekil yedek, string yedekRenk)
    {
        GorevCizimi cizim = Bul(ad);
        if (cizim != null && cizim.yeriVar) yer = cizim.yer;
        return Kopya(ad, ad, yer, boyut, sira, yedek, yedekRenk);
    }

    // Yerini oyunun belirlediği parça (vagon, pil, nokta): çizimden sadece resim ve boy alınır.
    // cizimBoyu kapalıysa en olarak verilen boyut kullanılır (Inspector'dan ayarlanan parçalar için).
    protected Parca Kopya(string ad, string nesneAdi, Vector2 yer, Vector2 boyut, int sira, Sekil yedek, string yedekRenk, bool cizimBoyu = true)
    {
        GorevCizimi cizim = Bul(ad);
        if (cizim != null)
        {
            Vector2 resimBoyu = cizim.resim.bounds.size;
            boyut = cizim.yeriVar && cizimBoyu ? cizim.boyut : new Vector2(boyut.x, boyut.x * resimBoyu.y / resimBoyu.x);
        }

        var parca = new Parca(nesneAdi, transform, yer, boyut, sira, yedek == Sekil.Daire);
        if (cizim != null) Resim(parca.Kok, cizim.resim, boyut);
        else SekilEkle(parca, yedek, Vector2.zero, boyut, yedekRenk, 0);
        return parca;
    }

    protected Parca BosParca(string ad, Vector2 yer, Vector2 boyut, int sira) =>
        new Parca(ad, transform, yer, boyut, sira, false);

    protected SpriteRenderer Resim(Transform ust, Sprite sprite, Vector2 boyut)
    {
        var resim = new GameObject("Resim").AddComponent<SpriteRenderer>();
        resim.transform.SetParent(ust, false);
        resim.sprite = sprite;
        Vector2 asil = sprite.bounds.size;
        resim.transform.localScale = new Vector3(boyut.x / asil.x, boyut.y / asil.y, 1f);
        return resim;
    }

    // Parçanın üstüne basit şekil ekler (yer parçanın ortasına göre).
    protected SpriteRenderer SekilEkle(Parca parca, Sekil sekil, Vector2 yer, Vector2 boyut, string renk, int sira, float aci = 0f)
    {
        var resim = new GameObject("Sekil").AddComponent<SpriteRenderer>();
        resim.transform.SetParent(parca.Kok, false);
        resim.transform.localPosition = yer;
        resim.transform.localRotation = Quaternion.Euler(0f, 0f, aci);
        resim.color = Renk(renk);
        resim.sortingOrder = sira;
        if (sekil == Sekil.Kutu)
        {
            resim.sprite = sekiller.kutu;
            resim.drawMode = SpriteDrawMode.Sliced; // köşeler bozulmadan uzar
            resim.size = boyut;
        }
        else
        {
            resim.sprite = sekil == Sekil.Daire ? sekiller.daire : sekiller.kare;
            resim.transform.localScale = new Vector3(boyut.x, boyut.y, 1f);
        }
        return resim;
    }

    protected TMP_Text YaziEkle(Parca parca, string metin, Vector2 yer, float punto, string renk, int sira)
    {
        var yazi = new GameObject("Yazi").AddComponent<TextMeshPro>();
        yazi.transform.SetParent(parca.Kok, false);
        yazi.transform.localPosition = yer;
        yazi.rectTransform.sizeDelta = new Vector2(300f, 100f);
        yazi.font = sekiller.font;
        yazi.fontStyle = FontStyles.Bold;
        yazi.text = metin;
        yazi.fontSize = punto * 10f; // TextMeshPro'da 10 punto = 1 birim
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.textWrappingMode = TextWrappingModes.NoWrap;
        yazi.color = Renk(renk);
        yazi.sortingOrder = sira;
        return yazi;
    }

    // Beyaz yuvarlak içinde numara (dikiş noktası, kapak).
    protected void NumaraEkle(Parca parca, int no, Vector2 yer, float cap, int sira)
    {
        SekilEkle(parca, Sekil.Daire, yer, Vector2.one * cap, "#FF5C7A", sira);
        SekilEkle(parca, Sekil.Daire, yer, Vector2.one * (cap * 0.78f), "#FFFFFF", sira + 1);
        YaziEkle(parca, no.ToString(), yer, cap * 0.62f, "#A81E45", sira + 2);
    }

    // İki oyunda kullanılan ayıcık. Çizimi yoksa yuvarlaklardan kurulur.
    protected Parca AyiKoy(Vector2 merkez, float olcek)
    {
        Vector2 yer = merkez + new Vector2(0f, 45f * olcek);
        Parca ayi = Koy("Ayi", yer, new Vector2(356f, 430f) * olcek, 45, Sekil.Daire, "#00000000");
        if (CizimVar("Ayi")) return ayi;

        void Yuvarlak(float x, float y, float en, float boy, string renk, int sira) =>
            SekilEkle(ayi, Sekil.Daire, new Vector2(x, -y - 45f) * olcek, new Vector2(en, boy) * olcek, renk, sira);
        foreach (int yon in new[] { -1, 1 })
        {
            Yuvarlak(72 * yon, -222, 70, 70, "#E9A66C", 1);
            Yuvarlak(128 * yon, -10, 84, 140, "#E9A66C", 1);
            Yuvarlak(78 * yon, 132, 104, 72, "#E9A66C", 1);
            Yuvarlak(36 * yon, -166, 18, 18, "#55190F", 7);
        }
        Yuvarlak(0, 30, 256, 250, "#E9A66C", 3);
        Yuvarlak(0, 42, 156, 164, "#FFEBD0", 4);
        Yuvarlak(0, -150, 184, 184, "#E9A66C", 5);
        Yuvarlak(0, -122, 80, 60, "#FFEBD0", 6);
        Yuvarlak(0, -136, 26, 18, "#55190F", 7);
        return ayi;
    }

    // Aletin ucu farede dursun. uc: ucun, alet resminin ortasına göre yeri (Kur sırasında çizimden hesaplanır).
    protected static void AletiTasi(Parca alet, Vector2 fare, Vector2 uc)
    {
        if (OyunPenceresi.Icinde(fare)) alet.Yer = fare - uc;
    }

    // Adı "Sus" ile başlayan çizimler (gölge, makara, boya kutuları...) arkada durur, tıklanmaz.
    private void SusleriKoy()
    {
        foreach (GorevCizimi cizim in cizimler)
        {
            if (!cizim.ad.StartsWith("Sus") || !cizim.yeriVar || cizim.resim == null) continue;
            Koy(cizim.ad, cizim.yer, cizim.boyut, 43, Sekil.Kare, "#FFFFFF");
        }
    }

    // Yeşil dolan çubuk: boyama, kurma, kızak parlatma.
    protected class DolumCubugu
    {
        private const float Boy = 10f;
        private readonly Transform dolgu;
        private readonly float en;

        public DolumCubugu(Gorev gorev, Vector2 yer, float cerceveEni)
        {
            en = cerceveEni - 18f; // dolgu çerçevenin yuvarlak uçlarına taşmasın
            Parca kok = gorev.Kopya("IlerlemeCubugu", "DolumCubugu", yer, new Vector2(cerceveEni, 24f), 60, Sekil.Kare, "#C07A0C");
            if (!gorev.CizimVar("IlerlemeCubugu"))
                gorev.SekilEkle(kok, Sekil.Kare, Vector2.zero, new Vector2(cerceveEni - 8f, 16f), "#FFFFFF", 1);
            dolgu = gorev.SekilEkle(kok, Sekil.Kare, Vector2.zero, new Vector2(en, Boy), "#3DBE7B", 2).transform;
            Doldur(0f);
        }

        public void Doldur(float oran)
        {
            oran = Mathf.Clamp01(oran);
            dolgu.localScale = new Vector3(en * oran, Boy, 1f);
            dolgu.localPosition = new Vector3(-en * (1f - oran) / 2f, 0f, 0f); // sol kenar sabit kalır
        }
    }
}
