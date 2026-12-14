using System.Collections.Generic;
using UnityEngine;

// Tren: yukarıda karışık duran vagonları lokomotifin arkasındaki numaralı yerlere sürükle.
public class TrenGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(2, 4)] private int vagonSayisi = 3;
    [SerializeField] private float oturmaMesafesi = 60f;

    private static readonly Vector2 IlkYer = new Vector2(-122f, -37f); // ilk vagonun lokomotife bağlı duracağı nokta
    private static readonly Vector2 NumaraYeri = new Vector2(-10f, -23f); // vagondaki beyaz yuvarlak
    private static readonly Vector2 VagonBoyu = new Vector2(176f, 174f);
    private static readonly string[] Renkler = { "#55BDF7", "#B57BF2", "#4FD6A0", "#FFB05E" };

    private readonly List<Parca> vagonlar = new List<Parca>();
    private readonly List<Parca> yuvalar = new List<Parca>();
    private readonly Surukleme surukleme = new Surukleme();
    private bool[] yerlesti;
    private int yerlesen;

    public override float Ilerleme => (float)yerlesen / vagonSayisi;
    public override bool Bitti => yerlesen >= vagonSayisi;
    public override bool ParcaElde => surukleme.Elde != null;
    public override bool ParcaMi(Vector2 fare) => Alttaki(fare) >= 0;

    protected override void Kur()
    {
        yerlesti = new bool[vagonSayisi];

        Parca ray = Koy("Ray", Svg(500, 686), new Vector2(850f, 34f), 44, Sekil.Kare, "#00000000");
        if (!CizimVar("Ray"))
        {
            SekilEkle(ray, Sekil.Kare, new Vector2(0f, 10f), new Vector2(850f, 9f), "#6B7A99", 1);
            for (int i = 0; i < 15; i++)
                SekilEkle(ray, Sekil.Kare, new Vector2(-400f + i * 57f, -8f), new Vector2(26f, 16f), "#C49A5E", 0);
        }

        Parca lokomotif = Koy("Lokomotif", Svg(183, 574), new Vector2(190f, 200f), 46, Sekil.Kare, "#00000000");
        if (!CizimVar("Lokomotif"))
        {
            SekilEkle(lokomotif, Sekil.Kutu, new Vector2(0f, -30f), new Vector2(176f, 84f), "#FF5C7A", 1);
            SekilEkle(lokomotif, Sekil.Kutu, new Vector2(-42f, 30f), new Vector2(88f, 110f), "#FF8090", 0);
            SekilEkle(lokomotif, Sekil.Kare, new Vector2(48f, 36f), new Vector2(34f, 60f), "#4B3563", 0);
            TekerlekCiz(lokomotif, 42f, -73f, 54f);
        }

        float aralik = vagonSayisi <= 3 ? 166f : 152f;
        List<int> karisik = KarisikSira(vagonSayisi);
        for (int i = 0; i < vagonSayisi; i++)
        {
            Parca yuva = Kopya("VagonYeri", "Yuva" + (i + 1), IlkYer + new Vector2(aralik * i, 0f), VagonBoyu, 45, Sekil.Kare, "#00000000");
            if (!CizimVar("VagonYeri"))
            {
                SekilEkle(yuva, Sekil.Kutu, new Vector2(-10f, -18f), new Vector2(146f, 80f), "#FFFFFF", 0);
                SekilEkle(yuva, Sekil.Kutu, new Vector2(-10f, -18f), new Vector2(134f, 68f), "#FFD23F", 1);
            }
            YaziEkle(yuva, (i + 1).ToString(), new Vector2(-10f, -18f), 40f, "#FFFFFF", 2);
            yuvalar.Add(yuva);

            float baslangicX = 570f + (karisik[i] - (vagonSayisi - 1) / 2f) * 165f;
            Parca vagon = Kopya("Vagon" + (i + 1), "Vagon" + (i + 1), Svg(baslangicX, 428), VagonBoyu, 50, Sekil.Kare, "#00000000");
            if (!CizimVar("Vagon" + (i + 1)))
            {
                SekilEkle(vagon, Sekil.Kare, new Vector2(-10f, 40f), new Vector2(50f, 44f), "#FFD93F", 0);
                SekilEkle(vagon, Sekil.Kutu, new Vector2(-10f, -14f), new Vector2(148f, 80f), Renkler[i], 1);
                SekilEkle(vagon, Sekil.Daire, NumaraYeri, Vector2.one * 44f, "#FFFFFF", 4);
                TekerlekCiz(vagon, 36f, -61f, 42f, -10f);
            }
            YaziEkle(vagon, (i + 1).ToString(), NumaraYeri, 32f, "#2E1C45", 5);
            vagonlar.Add(vagon);
        }
    }

    private void TekerlekCiz(Parca parca, float x, float y, float cap, float orta = 0f)
    {
        foreach (int yon in new[] { -1, 1 })
        {
            SekilEkle(parca, Sekil.Daire, new Vector2(orta + x * yon, y), Vector2.one * cap, "#FFD93F", 2);
            SekilEkle(parca, Sekil.Daire, new Vector2(orta + x * yon, y), Vector2.one * (cap * 0.3f), "#C07A0C", 3);
        }
    }

    // 0..n-1 sayılarını karıştırır; hazır sıralı gelirse ilk ikisini değiştirir.
    private static List<int> KarisikSira(int n)
    {
        var sira = new List<int>();
        for (int i = 0; i < n; i++) sira.Insert(Random.Range(0, i + 1), i);
        bool sirali = true;
        for (int i = 0; i < n; i++) sirali &= sira[i] == i;
        if (sirali) (sira[0], sira[1]) = (sira[1], sira[0]);
        return sira;
    }

    // Vagon resimleri hafif üst üste binebilir; ortası fareye en yakın olan tutulur.
    private int Alttaki(Vector2 fare)
    {
        int bulunan = -1;
        for (int i = 0; i < vagonlar.Count; i++)
        {
            if (yerlesti[i] || !vagonlar[i].Icinde(fare)) continue;
            if (bulunan < 0 || Vector2.Distance(fare, vagonlar[i].Yer) < Vector2.Distance(fare, vagonlar[bulunan].Yer)) bulunan = i;
        }
        return bulunan;
    }

    public override void Bas(Vector2 fare)
    {
        int i = Alttaki(fare);
        if (i >= 0) surukleme.Al(vagonlar[i], fare);
    }

    public override void Tut(Vector2 fare, float gecenSure) => surukleme.Tasi(fare);

    public override void Birak()
    {
        if (surukleme.Elde == null) return;
        int no = vagonlar.IndexOf(surukleme.Elde);
        Vector2 yer = surukleme.Elde.Yer;
        if (Vector2.Distance(yer, yuvalar[no].Yer) <= oturmaMesafesi)
        {
            surukleme.Birak();
            vagonlar[no].Yer = yuvalar[no].Yer;
            yuvalar[no].Gorunur = false;
            yerlesti[no] = true;
            yerlesen++;
            Sesler.Cal(Ses.Tak);
            return;
        }

        for (int i = 0; i < vagonSayisi; i++) // başka numaranın yerine bırakıldı
            if (Vector2.Distance(yer, yuvalar[i].Yer) <= oturmaMesafesi) Olmadi();
        surukleme.EveGonder();
    }

    public override void Iptal() => surukleme.EveGonder();
}
