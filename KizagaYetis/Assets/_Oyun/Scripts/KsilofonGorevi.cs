using System.Collections.Generic;
using UnityEngine;

// Ksilofon: oyun önce renk sırasını gösterir, oyuncu aynı sırayla çubuklara tıklar. Her turda sıra uzar.
public class KsilofonGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField] private int[] notaSayilari = { 2, 3, 4 }; // her turun uzunluğu
    [SerializeField] private float gostermeAraligi = 0.5f;     // gösterilen iki nota arası (saniye)

    private const float BaslamaBeklemesi = 0.6f;
    private const float ParlamaSuresi = 0.3f;
    private const int EnCokNota = 5;

    private static readonly string[] Renkler = { "#FF5C7A", "#FFD93F", "#4FD6A0", "#55BDF7" };
    private static readonly float[] Boylar = { 326f, 290f, 250f, 210f };

    private readonly List<Parca> cubuklar = new List<Parca>();
    private readonly List<GameObject> haleler = new List<GameObject>();
    private readonly List<SpriteRenderer> noktalar = new List<SpriteRenderer>();
    private readonly List<GameObject> noktaTikleri = new List<GameObject>();
    private readonly List<int> sira = new List<int>();
    private SiraliTiklama tiklama;
    private Parca tokmak;
    private Vector2 tokmakUcu;
    private int tur;
    private int gosterilen;
    private float sonrakiNotayaKalan;
    private float parlamaKalan;

    public bool Gosteriyor { get; private set; }
    public int BeklenenCubuk => tiklama.Beklenen;
    public override float Ilerleme => (float)tur / notaSayilari.Length;
    public override bool Bitti => tur >= notaSayilari.Length;
    public override bool ParcaElde => false; // tıklama bir andır, elde parça kalmaz
    public override bool ParcaMi(Vector2 fare) => !Bitti && !Gosteriyor && tiklama.Alttaki(fare) >= 0;

    protected override void Kur()
    {
        Parca govde = Koy("Govde", Svg(500, 587), new Vector2(576f, 284f), 44, Sekil.Kare, "#00000000");
        if (!CizimVar("Govde"))
        {
            SekilEkle(govde, Sekil.Kare, new Vector2(0f, 103f), new Vector2(576f, 28f), "#E5A45C", 0, -4f);
            SekilEkle(govde, Sekil.Kare, new Vector2(0f, -103f), new Vector2(576f, 28f), "#E5A45C", 0, 4f);
        }

        for (int i = 0; i < Renkler.Length; i++)
        {
            Parca cubuk = Koy("Cubuk" + (i + 1), Svg(290 + 140 * i, 586), new Vector2(110f, Boylar[i]), 47, Sekil.Kutu, Renkler[i]);
            SpriteRenderer hale = SekilEkle(cubuk, Sekil.Kutu, Vector2.zero, cubuk.Boyut + Vector2.one * 24f, "#FFFFFF", -1);
            hale.gameObject.SetActive(false);
            cubuklar.Add(cubuk);
            haleler.Add(hale.gameObject);
        }

        Parca panel = Koy("NotaSeridi", Svg(500, 366), new Vector2(300f, 64f), 60, Sekil.Kutu, "#FFFFFF");
        for (int i = 0; i < EnCokNota; i++)
        {
            SpriteRenderer nokta = SekilEkle(panel, Sekil.Daire, Vector2.zero, Vector2.one * 40f, "#FFFFFF", 2);
            noktalar.Add(nokta);
            SpriteRenderer tik = SekilEkle(panel, Sekil.Daire, Vector2.zero, Vector2.one * 18f, "#FFFFFF", 3);
            noktaTikleri.Add(tik.gameObject);
        }

        tokmak = Koy("Tokmak", Svg(254, 633), new Vector2(158f, 186f), 70, Sekil.Kare, "#00000000");
        if (!CizimVar("Tokmak"))
        {
            SekilEkle(tokmak, Sekil.Kare, Vector2.zero, new Vector2(18f, 180f), "#E5A45C", 0, -37f);
            SekilEkle(tokmak, Sekil.Daire, new Vector2(44f, 58f), new Vector2(66f, 66f), "#FF7C9A", 1);
        }
        tokmakUcu = Svg(300, 575) - tokmak.Yer;
        YeniSira();
    }

    private void YeniSira()
    {
        sira.Clear();
        int uzunluk = Mathf.Clamp(notaSayilari[tur], 1, EnCokNota);
        while (sira.Count < uzunluk)
        {
            int nota = Random.Range(0, cubuklar.Count);
            if (sira.Count == 0 || sira[sira.Count - 1] != nota) sira.Add(nota); // aynı renk üst üste gelmesin, karışmasın
        }
        for (int i = 0; i < EnCokNota; i++)
        {
            noktalar[i].gameObject.SetActive(i < uzunluk);
            var yer = new Vector3((i - (uzunluk - 1) / 2f) * 50f, 0f, 0f);
            noktalar[i].transform.localPosition = yer;
            noktaTikleri[i].transform.localPosition = yer;
        }
        SirayiGoster();
    }

    // Aynı sırayı baştan gösterir: yeni turda, yanlış notada ve Noel Baba bakınca.
    private void SirayiGoster()
    {
        tiklama = new SiraliTiklama(cubuklar, sira);
        Gosteriyor = true;
        gosterilen = 0;
        sonrakiNotayaKalan = BaslamaBeklemesi;
        Sondur();
        NoktalariYenile();
    }

    private void NoktalariYenile()
    {
        for (int i = 0; i < EnCokNota; i++)
        {
            bool acildi = i < sira.Count && i < gosterilen;
            noktalar[i].color = Renk(acildi ? Renkler[sira[i]] : "#E3E6EE");
            noktaTikleri[i].SetActive(i < tiklama.Adim);
        }
    }

    public override void Gezin(Vector2 fare) => AletiTasi(tokmak, fare, tokmakUcu);

    public override void Bas(Vector2 fare)
    {
        if (!ParcaMi(fare)) return;
        Parlat(tiklama.Alttaki(fare));
        if (tiklama.Tikla(fare) == TikSonucu.Yanlis)
        {
            Olmadi();
            SirayiGoster();
            return;
        }

        NoktalariYenile();
        if (!tiklama.Bitti) return;
        tur++;
        if (!Bitti) YeniSira();
    }

    public override void Iptal() { }

    public override void NoelBakti()
    {
        if (!Bitti) SirayiGoster();
    }

    protected override void HerKare(float gecenSure)
    {
        parlamaKalan -= gecenSure;
        if (parlamaKalan <= 0f) Sondur();
        if (!Gosteriyor) return;

        sonrakiNotayaKalan -= gecenSure;
        if (sonrakiNotayaKalan > 0f) return;
        if (gosterilen >= sira.Count)
        {
            Gosteriyor = false; // sıra oyuncuda
            return;
        }
        Parlat(sira[gosterilen]);
        gosterilen++;
        NoktalariYenile();
        sonrakiNotayaKalan = gostermeAraligi;
    }

    private void Parlat(int no)
    {
        Sondur();
        haleler[no].SetActive(true);
        Sesler.Cal(Ses.Nota1 + no); // uzun çubuk kalın, kısa çubuk ince
        parlamaKalan = ParlamaSuresi;
    }

    private void Sondur()
    {
        foreach (GameObject hale in haleler) hale.SetActive(false);
    }
}
