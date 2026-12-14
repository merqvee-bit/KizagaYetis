using System.Collections.Generic;
using UnityEngine;

// Kızak parlatma: basılı tutup bezi lekelerin üstünde ileri geri gezdir. Leke ovuldukça solar, kaldığı kadar durur.
public class KizakParlatmaGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(1, 5)] private int lekeSayisi = 5;
    [SerializeField] private float ovmaYolu = 1100f; // bir lekenin çıkması için üstünde gidilecek yol (pencere eni 900)
    [SerializeField] private float bezPayi = 22f;    // bezin kenarı da temizler

    private static readonly Vector2[] LekeYerleri = { Svg(300, 520), Svg(345, 625), Svg(480, 610), Svg(615, 605), Svg(745, 630) };

    private readonly Gezdirme gezdirme = new Gezdirme();
    private readonly List<Parca> lekeler = new List<Parca>();
    private float[] temizlik; // 0 = kirli, 1 = temiz
    private Parca bez;
    private DolumCubugu cubuk;
    private bool lekedeyiz;

    public override bool ParcaElde => gezdirme.Basili && lekedeyiz && !Bitti;
    public override bool ParcaMi(Vector2 fare) => LekeBul(fare) >= 0;

    public override bool Bitti
    {
        get
        {
            foreach (float t in temizlik)
                if (t < 1f) return false;
            return true;
        }
    }

    public override float Ilerleme
    {
        get
        {
            float toplam = 0f;
            foreach (float t in temizlik) toplam += t;
            return toplam / lekeSayisi;
        }
    }

    protected override void Kur()
    {
        temizlik = new float[lekeSayisi];
        Parca kizak = Koy("Kizak", Svg(512, 565), new Vector2(620f, 360f), 45, Sekil.Kare, "#00000000");
        if (!CizimVar("Kizak"))
        {
            SekilEkle(kizak, Sekil.Daire, new Vector2(-135f, 100f), new Vector2(170f, 150f), "#E5A45C", 0);
            SekilEkle(kizak, Sekil.Kare, new Vector2(0f, -168f), new Vector2(600f, 18f), "#FFD93F", 0);
            foreach (int x in new[] { -170, 130 })
                SekilEkle(kizak, Sekil.Kare, new Vector2(x, -130f), new Vector2(14f, 70f), "#C07A0C", 0);
            SekilEkle(kizak, Sekil.Kutu, new Vector2(10f, -45f), new Vector2(580f, 124f), "#FF4A5E", 1);
            SekilEkle(kizak, Sekil.Kutu, new Vector2(-205f, 5f), new Vector2(150f, 225f), "#FF4A5E", 1);
        }

        for (int i = 0; i < lekeSayisi; i++)
        {
            Parca leke = Kopya("Leke", "Leke" + (i + 1), LekeYerleri[i], new Vector2(126f, 54f), 48, Sekil.Daire, "#8A5A3C");
            lekeler.Add(leke);
        }

        cubuk = new DolumCubugu(this, Svg(610, 350), 200f);
        bez = Koy("Bez", Svg(517, 616), new Vector2(128f, 100f), 70, Sekil.Daire, "#8ED4FF");
    }

    public override void Gezin(Vector2 fare) => AletiTasi(bez, fare, Vector2.zero);

    public override void Bas(Vector2 fare)
    {
        gezdirme.Basla(fare);
        lekedeyiz = LekeBul(fare) >= 0;
    }

    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (!gezdirme.Basili || Bitti) return;
        gezdirme.Gez(fare, 10f, Ov);
        lekedeyiz = LekeBul(fare) >= 0;
        cubuk.Doldur(Ilerleme);
    }

    public override void Birak() => Iptal();

    public override void Iptal()
    {
        gezdirme.Birak();
        lekedeyiz = false;
    }

    private void Ov(Vector2 nokta, float yol)
    {
        int i = LekeBul(nokta);
        if (i < 0) return;
        if (yol > 0f) Sesler.Surdur(Ses.Surtme, 1.2f); // bez fırçadan biraz ince ses çıkarır
        temizlik[i] = Mathf.Min(1f, temizlik[i] + yol / ovmaYolu);
        lekeler[i].Saydamlik(1f - temizlik[i]);
        if (temizlik[i] >= 1f) lekeler[i].Gorunur = false;
    }

    // Noktadaki henüz çıkmamış leke; yoksa -1.
    private int LekeBul(Vector2 nokta)
    {
        for (int i = 0; i < lekeler.Count; i++)
            if (temizlik[i] < 1f && lekeler[i].Icinde(nokta, bezPayi)) return i;
        return -1;
    }
}
