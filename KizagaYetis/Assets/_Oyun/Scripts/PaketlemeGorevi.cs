using System.Collections.Generic;
using UnityEngine;

// Paketleme: dört kapağa sırayla tıkla, sonra fiyongu kutunun üstüne sürükle.
public class PaketlemeGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(1, 5)] private int kutuSayisi = 1;
    [SerializeField] private float oturmaMesafesi = 70f;
    [SerializeField] private float yeniKutuBekleme = 0.6f;

    private static readonly int[] KapakSirasi = { 0, 1, 2, 3 };
    private const int KutuAdimi = 5; // 4 kapak + fiyonk

    private readonly List<Parca> kapaklar = new List<Parca>();
    private readonly Surukleme surukleme = new Surukleme();
    private SiraliTiklama tiklama;
    private Parca acikKutu;
    private Parca kapaliKutu;
    private Parca fiyonk;
    private Parca fiyonkYeri;
    private Vector2 fiyonkEvi;
    private int bitenKutu;
    private float bekleme;

    public override float Ilerleme => (float)(bitenKutu * KutuAdimi + (Bitti || bekleme > 0f ? 0 : tiklama.Adim)) / (kutuSayisi * KutuAdimi);
    public override bool Bitti => bitenKutu >= kutuSayisi;
    public override bool ParcaElde => surukleme.Elde != null;

    public override bool ParcaMi(Vector2 fare)
    {
        if (Bitti || bekleme > 0f) return false;
        return tiklama.Bitti ? fiyonk.Icinde(fare, 8f) : tiklama.Alttaki(fare) >= 0;
    }

    protected override void Kur()
    {
        acikKutu = Koy("Kutu", Svg(500, 606), new Vector2(326f, 278f), 46, Sekil.Kare, "#00000000");
        if (!CizimVar("Kutu"))
        {
            SekilEkle(acikKutu, Sekil.Kare, new Vector2(0f, 100f), new Vector2(300f, 70f), "#6C35A8", 0);
            SekilEkle(acikKutu, Sekil.Daire, new Vector2(0f, 120f), new Vector2(110f, 110f), "#E9A66C", 1); // içindeki ayıcık
            KutuCiz(acikKutu);
        }
        kapaliKutu = Koy("KutuKapali", Svg(500, 625), new Vector2(340f, 240f), 47, Sekil.Kare, "#00000000");
        if (!CizimVar("KutuKapali"))
        {
            KutuCiz(kapaliKutu);
            SekilEkle(kapaliKutu, Sekil.Kutu, new Vector2(0f, 90f), new Vector2(340f, 56f), "#CDA0FA", 4);
            SekilEkle(kapaliKutu, Sekil.Kare, new Vector2(0f, 90f), new Vector2(44f, 56f), "#FF7C9A", 5);
        }

        KapakEkle(1, Svg(500, 429), new Vector2(284f, 82f), Svg(590, 424), 45);
        KapakEkle(2, Svg(311, 479), new Vector2(118f, 82f), Svg(312, 482), 48);
        KapakEkle(3, Svg(689, 479), new Vector2(118f, 82f), Svg(688, 482), 48);
        KapakEkle(4, Svg(500, 556), new Vector2(320f, 72f), Svg(500, 556), 48);

        fiyonkYeri = BosParca("FiyonkYeri", Svg(500, 530), new Vector2(150f, 100f), 49);
        SekilEkle(fiyonkYeri, Sekil.Kutu, Vector2.zero, new Vector2(170f, 110f), "#FFFFFF88", 0);

        fiyonk = Koy("Fiyonk", Svg(815, 648), new Vector2(186f, 140f), 55, Sekil.Kare, "#00000000");
        if (!CizimVar("Fiyonk"))
        {
            SekilEkle(fiyonk, Sekil.Daire, new Vector2(-45f, 10f), new Vector2(90f, 70f), "#FF7C9A", 0);
            SekilEkle(fiyonk, Sekil.Daire, new Vector2(45f, 10f), new Vector2(90f, 70f), "#FF7C9A", 0);
            SekilEkle(fiyonk, Sekil.Daire, new Vector2(0f, 10f), new Vector2(40f, 40f), "#FF9FB5", 1);
        }
        fiyonkEvi = fiyonk.Yer;
        YeniKutu();
    }

    private void KutuCiz(Parca kutu)
    {
        SekilEkle(kutu, Sekil.Kutu, new Vector2(0f, -25f), new Vector2(320f, 222f), "#B57BF2", 2);
        SekilEkle(kutu, Sekil.Kare, new Vector2(0f, -25f), new Vector2(44f, 222f), "#FF7C9A", 3);
    }

    private void KapakEkle(int no, Vector2 yer, Vector2 boyut, Vector2 numaraYeri, int sira)
    {
        Parca kapak = Koy("Kapak" + no, yer, boyut, sira, Sekil.Kutu, "#C493F7");
        NumaraEkle(kapak, no, numaraYeri - kapak.Yer, 46f, 2);
        kapaklar.Add(kapak);
    }

    private void YeniKutu()
    {
        tiklama = new SiraliTiklama(kapaklar, KapakSirasi);
        foreach (Parca kapak in kapaklar) kapak.Gorunur = true;
        acikKutu.Gorunur = true;
        kapaliKutu.Gorunur = false;
        fiyonkYeri.Gorunur = false;
        fiyonk.Yer = fiyonkEvi;
        fiyonk.Saydamlik(0.45f); // sırası gelene kadar soluk
    }

    public override void Bas(Vector2 fare)
    {
        if (bekleme > 0f) return;
        if (tiklama.Bitti)
        {
            if (fiyonk.Icinde(fare, 8f)) surukleme.Al(fiyonk, fare);
            return;
        }

        int basilan = tiklama.Alttaki(fare);
        TikSonucu sonuc = tiklama.Tikla(fare);
        if (sonuc == TikSonucu.Yanlis) Olmadi();
        if (sonuc != TikSonucu.Dogru) return;
        kapaklar[basilan].Gorunur = false;
        Sesler.Cal(Ses.Tik);
        if (!tiklama.Bitti) return;
        acikKutu.Gorunur = false;
        kapaliKutu.Gorunur = true;
        fiyonkYeri.Gorunur = true;
        fiyonk.Saydamlik(1f);
    }

    public override void Tut(Vector2 fare, float gecenSure) => surukleme.Tasi(fare);

    public override void Birak()
    {
        if (surukleme.Elde == null) return;
        if (Vector2.Distance(fiyonk.Yer, fiyonkYeri.Yer) > oturmaMesafesi)
        {
            if (surukleme.Kimildadi) Olmadi();
            surukleme.EveGonder();
            return;
        }
        surukleme.Birak();
        fiyonk.Yer = fiyonkYeri.Yer;
        fiyonkYeri.Gorunur = false;
        Sesler.Cal(Ses.Tak);
        bitenKutu++;
        if (!Bitti) bekleme = yeniKutuBekleme;
    }

    public override void Iptal() => surukleme.EveGonder();

    protected override void HerKare(float gecenSure)
    {
        if (bekleme <= 0f) return;
        bekleme -= gecenSure;
        if (bekleme <= 0f) YeniKutu();
    }
}
