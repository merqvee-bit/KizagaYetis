using UnityEngine;

// Boyama: basılı tutup fırçayı roketin üstünde gezdir. Boş roketin üstünde, fırçanın geçtiği yerde boyalı roket açılır.
public class BoyamaGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField] private float fircaYaricapi = 26f;
    [SerializeField, Range(0.1f, 1f)] private float hedefOran = 0.9f; // roketin ne kadarı boyanınca biter

    private const int DokuBoyu = 512;

    private readonly Gezdirme gezdirme = new Gezdirme();
    private Parca roket;
    private Parca firca;
    private Vector2 fircaUcu;
    private DolumCubugu cubuk;

    private Texture2D doku;      // ekranda görünen boya
    private Color32[] boyali;    // roketin tam boyalı hâli
    private Color32[] acilan;    // şimdiye kadar açılan kısım
    private bool[] sayildi;
    private int toplam;
    private int boyanan;
    private bool roketteyiz;
    private bool dokuDegisti;

    public float BoyananOran => toplam == 0 ? 0f : (float)boyanan / toplam;
    public override float Ilerleme => Mathf.Min(1f, BoyananOran / hedefOran);
    public override bool Bitti => BoyananOran >= hedefOran;
    public override bool ParcaElde => gezdirme.Basili && roketteyiz && !Bitti;
    public override bool ParcaMi(Vector2 fare) => !Bitti && RoketMi(fare);

    protected override void Kur()
    {
        Vector2 yer = Svg(500, 530);
        var boyut = new Vector2(262f, 396f);
        bool cizimVar = CizimVar("RoketBos") && CizimVar("RoketBoyali");

        Parca bos;
        if (cizimVar)
        {
            bos = Koy("RoketBos", yer, boyut, 45, Sekil.Kare, "#FFFFFF");
            Texture2D kaynak = CizimDokusu("RoketBoyali");
            int en = Mathf.RoundToInt(DokuBoyu * (float)kaynak.width / kaynak.height);
            boyali = PikselleriOku(kaynak, en, DokuBoyu);
            doku = new Texture2D(en, DokuBoyu, TextureFormat.RGBA32, false);
        }
        else
        {
            bos = BosParca("RoketBos", yer, boyut, 45);
            int en = Mathf.RoundToInt(DokuBoyu * boyut.x / boyut.y);
            doku = new Texture2D(en, DokuBoyu, TextureFormat.RGBA32, false);
            var bosDoku = new Texture2D(en, DokuBoyu, TextureFormat.RGBA32, false);
            bosDoku.SetPixels32(YedekRoket(en, DokuBoyu, boyut, false));
            bosDoku.Apply();
            Resim(bos.Kok, SpriteYap(bosDoku), boyut);
            boyali = YedekRoket(en, DokuBoyu, boyut, true);
        }

        roket = bos;
        acilan = new Color32[boyali.Length];
        sayildi = new bool[boyali.Length];
        for (int i = 0; i < boyali.Length; i++)
        {
            acilan[i] = boyali[i];
            acilan[i].a = 0;
            if (boyali[i].a > 127) toplam++;
        }
        doku.wrapMode = TextureWrapMode.Clamp;
        DokuyuYenile();
        SpriteRenderer boyaResmi = Resim(roket.Kok, SpriteYap(doku), roket.Boyut);
        boyaResmi.name = "Boya";
        boyaResmi.sortingOrder = 1;

        cubuk = new DolumCubugu(this, Svg(790, 730), 180f);
        firca = Koy("Firca", Svg(625, 515), new Vector2(140f, 150f), 70, Sekil.Kare, "#00000000");
        if (!CizimVar("Firca"))
        {
            SekilEkle(firca, Sekil.Kare, new Vector2(15f, 17f), new Vector2(18f, 130f), "#FFB05E", 0, -42f);
            SekilEkle(firca, Sekil.Daire, new Vector2(-50f, -54f), new Vector2(42f, 42f), "#FF5C7A", 1);
        }
        fircaUcu = Svg(568, 582) - firca.Yer;
    }

    public override void Gezin(Vector2 fare) => AletiTasi(firca, fare, fircaUcu);

    public override void Bas(Vector2 fare) => gezdirme.Basla(fare);

    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (!gezdirme.Basili || Bitti) return;
        roketteyiz = false;
        gezdirme.Gez(fare, fircaYaricapi * 0.35f, (nokta, yol) =>
        {
            if (RoketMi(nokta)) roketteyiz = true;
            if (roketteyiz && yol > 0f) Sesler.Surdur(Ses.Surtme, 0.9f);
            Boya(nokta);
        });
        if (Bitti) HepsiniAc();
        if (dokuDegisti) DokuyuYenile();
        cubuk.Doldur(Ilerleme);
    }

    public override void Birak() => Iptal();

    public override void Iptal()
    {
        gezdirme.Birak();
        roketteyiz = false;
    }

    // Boyut, boyama dokusunun piksellerine çevrilir.
    private Vector2 Piksel(Vector2 nokta)
    {
        Vector2 oran = (nokta - roket.Yer) / roket.Boyut + Vector2.one * 0.5f;
        return new Vector2(oran.x * doku.width, oran.y * doku.height);
    }

    private bool RoketMi(Vector2 nokta)
    {
        Vector2 p = Piksel(nokta);
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
        if (x < 0 || y < 0 || x >= doku.width || y >= doku.height) return false;
        return boyali[y * doku.width + x].a > 127;
    }

    // Fırçanın değdiği dairedeki pikselleri açar.
    private void Boya(Vector2 nokta)
    {
        Vector2 orta = Piksel(nokta);
        float yaricap = fircaYaricapi * doku.height / roket.Boyut.y;
        int x0 = Mathf.Max(0, Mathf.FloorToInt(orta.x - yaricap - 1f)), x1 = Mathf.Min(doku.width - 1, Mathf.CeilToInt(orta.x + yaricap + 1f));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(orta.y - yaricap - 1f)), y1 = Mathf.Min(doku.height - 1, Mathf.CeilToInt(orta.y + yaricap + 1f));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int i = y * doku.width + x;
                if (boyali[i].a == 0) continue;
                float dx = x + 0.5f - orta.x, dy = y + 0.5f - orta.y;
                float kapsama = Mathf.Clamp01(yaricap - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                byte alfa = (byte)(boyali[i].a * kapsama);
                if (alfa <= acilan[i].a) continue;
                acilan[i].a = alfa;
                dokuDegisti = true;
                if (sayildi[i] || boyali[i].a <= 127 || kapsama < 0.5f) continue;
                sayildi[i] = true;
                boyanan++;
            }
    }

    // Hedefe ulaşınca kalan ufak boşluklar kendiliğinden dolar.
    private void HepsiniAc()
    {
        System.Array.Copy(boyali, acilan, boyali.Length);
        dokuDegisti = true;
        Iptal();
    }

    private void DokuyuYenile()
    {
        doku.SetPixels32(acilan);
        doku.Apply();
        dokuDegisti = false;
    }

    private void OnDestroy()
    {
        if (doku != null) Destroy(doku);
    }

    private static Sprite SpriteYap(Texture2D doku) =>
        Sprite.Create(doku, new Rect(0f, 0f, doku.width, doku.height), Vector2.one * 0.5f, 1f, 0, SpriteMeshType.FullRect);

    // İçe aktarılan çizim doğrudan okunamaz; önce ekran kartında kopyalanır, oradan okunur.
    private static Color32[] PikselleriOku(Texture2D kaynak, int en, int boy)
    {
        RenderTexture gecici = RenderTexture.GetTemporary(en, boy, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture onceki = RenderTexture.active;
        Graphics.Blit(kaynak, gecici);
        RenderTexture.active = gecici;
        var okunan = new Texture2D(en, boy, TextureFormat.RGBA32, false);
        okunan.ReadPixels(new Rect(0f, 0f, en, boy), 0, 0);
        RenderTexture.active = onceki;
        RenderTexture.ReleaseTemporary(gecici);
        Color32[] pikseller = okunan.GetPixels32();
        Destroy(okunan);
        return pikseller;
    }

    // Çizim yokken: elips gövde, iki kanat, egzoz ve yuvarlak pencere.
    private static Color32[] YedekRoket(int en, int boy, Vector2 boyut, bool boyaliMi)
    {
        var sonuc = new Color32[en * boy];
        Color32 govde = Renk(boyaliMi ? "#FF5C7A" : "#DDE2EC"), kanat = Renk(boyaliMi ? "#55BDF7" : "#C9CEDA");
        Color32 egzoz = Renk(boyaliMi ? "#FFD93F" : "#B9C2D3"), cam = Renk(boyaliMi ? "#BFE9FF" : "#EEF1F6");
        for (int py = 0; py < boy; py++)
            for (int px = 0; px < en; px++)
            {
                float x = ((px + 0.5f) / en - 0.5f) * boyut.x, y = ((py + 0.5f) / boy - 0.5f) * boyut.y;
                Color32 renk = default;
                if (Elips(x, y, -75f, -115f, 52f, 80f) || Elips(x, y, 75f, -115f, 52f, 80f)) renk = kanat;
                if (Mathf.Abs(x) < 48f && y < -130f && y > -192f) renk = egzoz;
                if (Elips(x, y, 0f, 10f, 78f, 185f) && y > -145f) renk = govde;
                if (Elips(x, y, 0f, 60f, 44f, 44f)) renk = cam;
                sonuc[py * en + px] = renk;
            }
        return sonuc;
    }

    private static bool Elips(float x, float y, float mx, float my, float rx, float ry)
    {
        float dx = (x - mx) / rx, dy = (y - my) / ry;
        return dx * dx + dy * dy <= 1f;
    }
}
