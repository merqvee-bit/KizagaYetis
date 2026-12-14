using System.Collections.Generic;
using UnityEngine;

// Pamuk doldurma: ayıcığa basılı tut, gösterge yükselir; yeşildeyken bırak. Noel Baba bakarsa o doldurma sıfırlanır.
public class PamukGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(1, 8)] private int doldurmaSayisi = 4;
    [SerializeField] private float tamDolmaSuresi = 2.8f; // gösterge en üste kaç saniyede çıkar
    [SerializeField, Range(0f, 1f)] private float yesilAlt = 0.5f; // çizimdeki yeşil alanla aynı olmalı
    [SerializeField, Range(0f, 1f)] private float yesilUst = 0.77f;

    private const float GostergeAltY = 729f, GostergeUstY = 391f, GostergeX = 850f;

    private readonly BasiliTutma tutma = new BasiliTutma();
    private readonly List<SpriteRenderer> sayac = new List<SpriteRenderer>();
    private Parca ayi;
    private Parca isaret;
    private Vector2 ayiYeri;
    private int dolan;

    public float Doluluk { get; private set; }
    public bool Yesilde => Doluluk >= yesilAlt && Doluluk <= yesilUst;
    public override float Ilerleme => (float)dolan / doldurmaSayisi;
    public override bool Bitti => dolan >= doldurmaSayisi;
    public override bool ParcaElde => tutma.Basili;
    public override bool ParcaMi(Vector2 fare) => !Bitti && ayi.Icinde(fare);

    protected override void Kur()
    {
        Parca torba = Koy("PamukTorbasi", Svg(230, 602), new Vector2(214f, 320f), 44, Sekil.Kare, "#00000000");
        if (!CizimVar("PamukTorbasi"))
        {
            foreach (int x in new[] { -60, 0, 60 })
                SekilEkle(torba, Sekil.Daire, new Vector2(x, 100f), new Vector2(90f, 90f), "#FFFFFF", 0);
            SekilEkle(torba, Sekil.Kutu, new Vector2(0f, -40f), new Vector2(200f, 240f), "#FFF6DF", 1);
        }

        ayi = AyiKoy(Svg(540, 600), 0.95f);
        ayiYeri = ayi.Yer;

        Parca gosterge = Koy("Gosterge", Svg(GostergeX, 560), new Vector2(66f, 366f), 46, Sekil.Kare, "#00000000");
        if (!CizimVar("Gosterge"))
        {
            SekilEkle(gosterge, Sekil.Kare, Vector2.zero, new Vector2(62f, 362f), "#FFFFFF", 0);
            GostergeBolumu(gosterge, 0f, yesilAlt, "#FFD93F");
            GostergeBolumu(gosterge, yesilAlt, yesilUst, "#3DBE7B");
            GostergeBolumu(gosterge, yesilUst, 1f, "#FF5C7A");
        }

        isaret = Kopya("Isaret", "Isaret", Svg(798, GostergeAltY), new Vector2(32f, 36f), 48, Sekil.Kare, "#00000000");
        if (!CizimVar("Isaret"))
            SekilEkle(isaret, Sekil.Kare, Vector2.zero, new Vector2(26f, 26f), "#FFFFFF", 0, 45f);

        // Kaç doldurma kaldığını gösteren yuvarlaklar.
        Parca sayacKoku = BosParca("Sayac", Svg(716, 762), Vector2.one, 48);
        for (int i = 0; i < doldurmaSayisi; i++)
        {
            float x = (i - (doldurmaSayisi - 1) / 2f) * 36f;
            SekilEkle(sayacKoku, Sekil.Daire, new Vector2(x, 0f), Vector2.one * 30f, "#C07A0C", 0);
            sayac.Add(SekilEkle(sayacKoku, Sekil.Daire, new Vector2(x, 0f), Vector2.one * 23f, "#FFFFFF", 1));
        }
        Goster();
    }

    private void GostergeBolumu(Parca gosterge, float alt, float ust, string renk)
    {
        float boy = GostergeAltY - GostergeUstY;
        SekilEkle(gosterge, Sekil.Kare, new Vector2(0f, ((alt + ust) / 2f - 0.5f) * boy), new Vector2(38f, (ust - alt) * boy), renk, 1);
    }

    public override void Bas(Vector2 fare)
    {
        if (ParcaMi(fare)) tutma.Basla(fare);
    }

    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (!tutma.Basili) return;
        Doluluk = Mathf.Min(1f, Doluluk + gecenSure / tamDolmaSuresi);
        Sesler.Surdur(Ses.Pamuk, 0.8f + 0.9f * Doluluk); // gösterge yükseldikçe ses incelir
        Goster();
    }

    public override void Birak()
    {
        if (!tutma.Basili) return;
        if (Yesilde)
        {
            dolan++;
            Sesler.Cal(Ses.Tak);
        }
        else Olmadi();
        Iptal();
    }

    public override void Iptal()
    {
        tutma.Birak();
        Doluluk = 0f;
        Goster();
    }

    private void Goster()
    {
        Vector2 yer = isaret.Yer;
        yer.y = Svg(0f, Mathf.Lerp(GostergeAltY, GostergeUstY, Doluluk)).y;
        isaret.Yer = yer;
        for (int i = 0; i < sayac.Count; i++) sayac[i].color = Renk(i < dolan ? "#3DBE7B" : "#FFFFFF");

        // Ayıcık doldukça şişer; ayakları yerinde kalır.
        float olcek = Mathf.Lerp(0.88f, 1f, Mathf.Min(1f, (dolan + Doluluk * 0.6f) / doldurmaSayisi));
        ayi.Kok.localScale = new Vector3(olcek, olcek, 1f);
        ayi.Yer = ayiYeri + new Vector2(0f, -ayi.Boyut.y / 2f * (1f - olcek));
    }
}
