using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Dikme: ayıcığın karnındaki numaralı noktalara sırayla tıkla. Her doğru nokta bir dikişe dönüşür.
public class DikmeGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(2, 12)] private int dikisSayisi = 6;
    [SerializeField] private float noktaCapi = 44f;
    [SerializeField] private float tiklamaPayi = 4f; // noktanın biraz dışına basmak da sayılır

    private const float UstY = 556f, AltY = 712f; // dikilecek yarığın iki ucu (SVG ölçüsü)

    private readonly List<Parca> noktalar = new List<Parca>();
    private readonly List<Parca> dikisler = new List<Parca>();
    private SiraliTiklama tiklama;
    private Parca hale;
    private Parca igne;
    private Vector2 igneUcu;

    public override float Ilerleme => (float)tiklama.Adim / dikisSayisi;
    public override bool Bitti => tiklama.Bitti;
    public override bool ParcaElde => false; // tıklama bir andır, elde parça kalmaz
    public override bool ParcaMi(Vector2 fare) => tiklama.Alttaki(fare) >= 0;

    protected override void Kur()
    {
        AyiKoy(Svg(500, 592), 1f);
        if (!CizimVar("Ayi")) // çizimde yarık ayıcığın üstünde hazır
        {
            Parca yarik = BosParca("Yarik", Svg(500, 634), new Vector2(40f, 160f), 46);
            SekilEkle(yarik, Sekil.Daire, Vector2.zero, new Vector2(44f, 172f), "#8A4A22", 0);
            SekilEkle(yarik, Sekil.Daire, Vector2.zero, new Vector2(34f, 160f), "#FFFFFF", 1);
        }

        hale = BosParca("Hale", Vector2.zero, Vector2.one * noktaCapi, 49);
        SekilEkle(hale, Sekil.Daire, Vector2.zero, Vector2.one * (noktaCapi * 1.35f), "#FFFFFF", 0);

        float aralik = (AltY - UstY) / (dikisSayisi - 1);
        float cap = Mathf.Min(noktaCapi, aralik * 2f - 2f); // çok dikişte noktalar üst üste binmesin
        for (int i = 0; i < dikisSayisi; i++)
        {
            float y = UstY + aralik * i;
            Parca nokta = Kopya("Nokta", "Nokta" + (i + 1), Svg(500f + (i % 2 == 0 ? -42f : 42f), y), Vector2.one * cap, 50, Sekil.Daire, "#FF5C7A", false);
            if (!CizimVar("Nokta")) SekilEkle(nokta, Sekil.Daire, Vector2.zero, Vector2.one * (cap * 0.78f), "#FFFFFF", 1);
            YaziEkle(nokta, (i + 1).ToString(), Vector2.zero, cap * 0.6f, "#A81E45", 2);
            noktalar.Add(nokta);

            Parca dikis = Kopya("Dikis", "Dikis" + (i + 1), Svg(500, y), new Vector2(52f, 24f), 48, Sekil.Kare, "#00000000");
            if (!CizimVar("Dikis"))
                foreach (float aci in new[] { 20f, -20f })
                    SekilEkle(dikis, Sekil.Kare, Vector2.zero, new Vector2(54f, 7f), "#FF5C7A", 0, aci);
            dikis.Gorunur = false;
            dikisler.Add(dikis);
        }
        tiklama = new SiraliTiklama(noktalar, Enumerable.Range(0, dikisSayisi).ToList(), tiklamaPayi);

        igne = Koy("Igne", Svg(595, 594), new Vector2(106f, 80f), 70, Sekil.Kare, "#00000000");
        if (!CizimVar("Igne")) SekilEkle(igne, Sekil.Kare, Vector2.zero, new Vector2(122f, 8f), "#8A93A8", 0, 36f);
        igneUcu = Svg(546, 630) - igne.Yer;
        HaleyiTasi();
    }

    public override void Gezin(Vector2 fare) => AletiTasi(igne, fare, igneUcu);

    public override void Bas(Vector2 fare)
    {
        int basilan = tiklama.Alttaki(fare);
        TikSonucu sonuc = tiklama.Tikla(fare);
        if (sonuc == TikSonucu.Yanlis) Olmadi();
        if (sonuc != TikSonucu.Dogru) return;
        noktalar[basilan].Gorunur = false;
        dikisler[basilan].Gorunur = true;
        HaleyiTasi();
    }

    public override void Iptal() { }

    // Sıradaki noktayı beyaz hale gösterir.
    private void HaleyiTasi()
    {
        hale.Gorunur = !tiklama.Bitti;
        if (!tiklama.Bitti) hale.Yer = noktalar[tiklama.Beklenen].Yer;
    }
}
