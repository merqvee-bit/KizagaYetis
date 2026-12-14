using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Dikme: iğneyi haleli noktadan tut, basılı tutarak sıradaki numaraya sürükle. Her varılan nokta bir dikiş atar.
// Bırakınca dikişler kalır; oyuncu son vardığı noktadan devam eder.
public class DikmeGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(2, 12)] private int dikisSayisi = 6; // nokta sayısı bunun bir fazlasıdır
    [SerializeField] private float noktaCapi = 44f;
    [SerializeField] private float tiklamaPayi = 10f; // noktanın biraz dışından geçmek de sayılır

    private const float UstY = 556f, AltY = 712f; // dikilecek yarığın iki ucu (SVG ölçüsü)
    private const float YanaAcilma = 50f;         // noktalar yarığın bir solunda bir sağında durur
    private const float YolAdimi = 6f;            // hızlı sürüklemede noktalar atlanmasın

    private readonly List<Parca> noktalar = new List<Parca>();
    private readonly List<Parca> dikisler = new List<Parca>();
    private readonly Gezdirme gezdirme = new Gezdirme();
    private Parca hale;
    private Parca igne;
    private Transform iplik;
    private Vector2 igneUcu;
    private int dikilen; // aynı zamanda iğnenin tutulacağı noktanın sırası

    public override float Ilerleme => (float)dikilen / dikisSayisi;
    public override bool Bitti => dikilen >= dikisSayisi;
    public override bool ParcaElde => gezdirme.Basili;
    public override bool ParcaMi(Vector2 fare) => noktalar.Any(n => n.Gorunur && n.Icinde(fare, tiklamaPayi));

    protected override void Kur()
    {
        AyiKoy(Svg(500, 592), 1f);
        if (!CizimVar("Ayi")) // çizimde yarık ayıcığın üstünde hazır
        {
            Parca yarik = BosParca("Yarik", Svg(500, 634), new Vector2(40f, 160f), 46);
            SekilEkle(yarik, Sekil.Daire, Vector2.zero, new Vector2(44f, 172f), "#8A4A22", 0);
            SekilEkle(yarik, Sekil.Daire, Vector2.zero, new Vector2(34f, 160f), "#FFFFFF", 1);
        }

        float aralik = (AltY - UstY) / dikisSayisi;
        float cap = Mathf.Min(noktaCapi, aralik * 2f - 2f); // çok dikişte noktalar üst üste binmesin
        hale = BosParca("Hale", Vector2.zero, Vector2.one * cap, 49);
        SekilEkle(hale, Sekil.Daire, Vector2.zero, Vector2.one * (cap * 1.5f), "#FFE14D", 0);

        for (int i = 0; i <= dikisSayisi; i++)
        {
            float y = UstY + aralik * i;
            float x = 500f + (i % 2 == 0 ? -YanaAcilma : YanaAcilma);
            Parca nokta = Kopya("Nokta", "Nokta" + (i + 1), Svg(x, y), Vector2.one * cap, 50, Sekil.Daire, "#FF5C7A", false);
            if (!CizimVar("Nokta")) SekilEkle(nokta, Sekil.Daire, Vector2.zero, Vector2.one * (cap * 0.78f), "#FFFFFF", 1);
            YaziEkle(nokta, (i + 1).ToString(), Vector2.zero, cap * 0.6f, "#A81E45", 2);
            noktalar.Add(nokta);
            if (i == dikisSayisi) break; // dikişler noktaların arasındadır

            Parca dikis = Kopya("Dikis", "Dikis" + (i + 1), Svg(500, y + aralik / 2f), new Vector2(52f, 24f), 48, Sekil.Kare, "#00000000");
            if (!CizimVar("Dikis"))
                foreach (float aci in new[] { 20f, -20f })
                    SekilEkle(dikis, Sekil.Kare, Vector2.zero, new Vector2(54f, 7f), "#FF5C7A", 0, aci);
            dikis.Gorunur = false;
            dikisler.Add(dikis);
        }

        iplik = SekilEkle(BosParca("Iplik", Vector2.zero, Vector2.one, 52), Sekil.Kare, Vector2.zero, Vector2.one, "#FF5C7A", 0).transform;
        iplik.gameObject.SetActive(false);

        igne = Koy("Igne", Svg(595, 594), new Vector2(106f, 80f), 70, Sekil.Kare, "#00000000");
        if (!CizimVar("Igne")) SekilEkle(igne, Sekil.Kare, Vector2.zero, new Vector2(122f, 8f), "#8A93A8", 0, 36f);
        igneUcu = Svg(546, 630) - igne.Yer;
        HaleyiTasi();
    }

    public override void Gezin(Vector2 fare) => AletiTasi(igne, fare, igneUcu);

    public override void Bas(Vector2 fare)
    {
        if (noktalar[dikilen].Icinde(fare, tiklamaPayi)) gezdirme.Basla(fare);
        else if (ParcaMi(fare)) Olmadi(); // sırası gelmeyen noktadan başlanmaz
        HaleyiTasi();
    }

    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (!gezdirme.Basili) return;
        gezdirme.Gez(fare, YolAdimi, (yer, _) => NoktayaVardiMi(yer));
        if (Bitti) Iptal();
        else IpligiCiz(noktalar[dikilen].Yer, fare);
    }

    private void NoktayaVardiMi(Vector2 yer)
    {
        if (Bitti || !noktalar[dikilen + 1].Icinde(yer, tiklamaPayi)) return;
        noktalar[dikilen].Gorunur = false;
        dikisler[dikilen].Gorunur = true;
        dikilen++;
        Sesler.Cal(Ses.Tik);
        if (Bitti) noktalar[dikilen].Gorunur = false;
        HaleyiTasi();
    }

    public override void Birak() => Iptal();

    // Dikişler kalır, sadece iğne elden çıkar.
    public override void Iptal()
    {
        gezdirme.Birak();
        iplik.gameObject.SetActive(false);
        HaleyiTasi();
    }

    // Sarı hale: iğne elde değilken tutulacak noktayı, eldeyken gidilecek noktayı gösterir.
    private void HaleyiTasi()
    {
        hale.Gorunur = !Bitti;
        if (!Bitti) hale.Yer = noktalar[gezdirme.Basili ? dikilen + 1 : dikilen].Yer;
    }

    // Son noktadan iğnenin ucuna gerilen pembe iplik.
    private void IpligiCiz(Vector2 bas, Vector2 son)
    {
        Vector2 fark = son - bas;
        iplik.gameObject.SetActive(true);
        iplik.localPosition = (bas + son) / 2f;
        iplik.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(fark.y, fark.x) * Mathf.Rad2Deg);
        iplik.localScale = new Vector3(fark.magnitude, 6f, 1f);
    }
}
