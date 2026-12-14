using System.Collections.Generic;
using UnityEngine;

// Robot pili: pile tıklayınca döner; + ucu doğru yöne bakınca robotun yuvasına sürüklenir.
public class RobotPiliGorevi : Gorev
{
    [Header("Zorluk")]
    [SerializeField, Range(1, 5)] private int robotSayisi = 2;
    [SerializeField] private float oturmaMesafesi = 60f;
    [SerializeField] private float yeniRobotBekleme = 0.7f;

    private const int PilSayisi = 2;

    private static readonly Vector2[] YuvaYerleri = { Svg(500, 553), Svg(500, 625) };
    private static readonly Vector2[] PilEvleri = { Svg(185, 660), Svg(815, 660) };

    private readonly List<Parca> piller = new List<Parca>();
    private readonly List<Parca> yuvalar = new List<Parca>();
    private readonly bool[] yuvaDolu = new bool[PilSayisi];
    private readonly bool[] pilTakili = new bool[PilSayisi];
    private readonly Surukleme surukleme = new Surukleme();
    private Parca robot;
    private SpriteRenderer sagGoz;
    private int bitenRobot;
    private int takilan;
    private float bekleme;

    // Robotun yüzü her seferinde ters döner; + ucu bir sağda bir solda olur.
    public float GerekenAci => bitenRobot % 2 == 0 ? 0f : 180f;

    public override float Ilerleme => (float)(bitenRobot * PilSayisi + (bekleme > 0f || Bitti ? 0 : takilan)) / (robotSayisi * PilSayisi);
    public override bool Bitti => bitenRobot >= robotSayisi;
    public override bool ParcaElde => surukleme.Elde != null;
    public override bool ParcaMi(Vector2 fare) => !Bitti && bekleme <= 0f && Alttaki(fare) >= 0;

    protected override void Kur()
    {
        robot = Koy("Robot", Svg(500, 540), new Vector2(368f, 450f), 45, Sekil.Kare, "#00000000");
        bool cizimVar = CizimVar("Robot"); // çizimde yuvalar ve + - işaretleri hazır
        if (!cizimVar) RobotCiz();
        sagGoz = SekilEkle(robot, Sekil.Daire, Svg(545, 393) - robot.Yer, new Vector2(30f, 30f), "#B9C2D3", 3);

        for (int i = 0; i < PilSayisi; i++)
        {
            Parca yuva = BosParca("PilYuvasi" + (i + 1), YuvaYerleri[i], new Vector2(140f, 48f), 46);
            if (!cizimVar)
            {
                SekilEkle(yuva, Sekil.Kare, Vector2.zero, new Vector2(146f, 54f), "#FFFFFF66", 0);
                SekilEkle(yuva, Sekil.Kare, Vector2.zero, new Vector2(140f, 48f), "#1E2740", 1);
                YaziEkle(yuva, "-", new Vector2(-48f, 0f), 44f, "#FFFFFF", 2);
                YaziEkle(yuva, "+", new Vector2(48f, 0f), 44f, "#FFFFFF", 2);
            }
            yuvalar.Add(yuva);

            Parca pil = Kopya("Pil", "Pil" + (i + 1), PilEvleri[i], new Vector2(133f, 49f), 50, Sekil.Kare, "#4FD6A0");
            if (!CizimVar("Pil"))
            {
                SekilEkle(pil, Sekil.Kare, new Vector2(42f, 0f), new Vector2(44f, 49f), "#FFD93F", 1);
                SekilEkle(pil, Sekil.Kare, new Vector2(69f, 0f), new Vector2(10f, 20f), "#C9CEDA", 1);
                YaziEkle(pil, "+", new Vector2(42f, 0f), 40f, "#8A4A0C", 2);
            }
            piller.Add(pil);
        }
        YeniRobot();
    }

    private void RobotCiz()
    {
        foreach (int yon in new[] { -1, 1 })
        {
            SekilEkle(robot, Sekil.Kutu, new Vector2(157f * yon, -35f), new Vector2(50f, 150f), "#9CC7EE", 0);
            SekilEkle(robot, Sekil.Daire, new Vector2(157f * yon, -124f), new Vector2(50f, 50f), "#FF5C7A", 1);
            SekilEkle(robot, Sekil.Kare, new Vector2(43f * yon, -190f), new Vector2(60f, 60f), "#FFD93F", 0);
        }
        SekilEkle(robot, Sekil.Kutu, new Vector2(0f, -50f), new Vector2(256f, 240f), "#7FB2E6", 1);
        SekilEkle(robot, Sekil.Kutu, new Vector2(0f, 139f), new Vector2(210f, 112f), "#9CC7EE", 1);
        SekilEkle(robot, Sekil.Kare, new Vector2(0f, -50f), new Vector2(180f, 156f), "#2E3A55", 2);
        SekilEkle(robot, Sekil.Daire, new Vector2(-45f, 147f), new Vector2(54f, 54f), "#FFFFFF", 2);
        SekilEkle(robot, Sekil.Daire, new Vector2(45f, 147f), new Vector2(54f, 54f), "#FFFFFF", 2);
        SekilEkle(robot, Sekil.Daire, new Vector2(-45f, 147f), new Vector2(30f, 30f), "#FFE14A", 3);
    }

    private void YeniRobot()
    {
        takilan = 0;
        robot.Kok.localScale = new Vector3(GerekenAci == 0f ? 1f : -1f, 1f, 1f);
        sagGoz.color = Renk("#B9C2D3");
        for (int i = 0; i < PilSayisi; i++)
        {
            yuvaDolu[i] = false;
            pilTakili[i] = false;
            yuvalar[i].Aci = GerekenAci; // yuvadaki + ve - işaretleri de yer değiştirir
            piller[i].Yer = PilEvleri[i];
            piller[i].Aci = GerekenAci + 90f * Random.Range(1, 4); // hiçbir pil hazır yönde başlamaz
        }
    }

    private int Alttaki(Vector2 fare)
    {
        for (int i = 0; i < PilSayisi; i++)
            if (!pilTakili[i] && piller[i].Icinde(fare, 12f)) return i;
        return -1;
    }

    public override void Bas(Vector2 fare)
    {
        if (!ParcaMi(fare)) return;
        surukleme.Al(piller[Alttaki(fare)], fare);
    }

    public override void Tut(Vector2 fare, float gecenSure) => surukleme.Tasi(fare);

    public override void Birak()
    {
        Parca pil = surukleme.Elde;
        if (pil == null) return;
        if (!surukleme.Kimildadi) // sürüklemedi, sadece tıkladı: çeyrek tur döner
        {
            surukleme.Birak();
            pil.Aci -= 90f;
            Sesler.Cal(Ses.Tik);
            return;
        }

        bool yonDogru = Mathf.Abs(Mathf.DeltaAngle(pil.Aci, GerekenAci)) < 1f;
        int yuva = YakinYuva(pil.Yer);
        if (yuva < 0 || !yonDogru)
        {
            if (yuva >= 0) Olmadi(); // yuvaya geldi ama ters
            surukleme.EveGonder();
            return;
        }

        surukleme.Birak();
        pil.Yer = yuvalar[yuva].Yer;
        yuvaDolu[yuva] = true;
        pilTakili[piller.IndexOf(pil)] = true;
        takilan++;
        Sesler.Cal(Ses.Tak);
        if (takilan < PilSayisi) return;
        sagGoz.color = Renk("#FFE14A"); // robot uyandı
        bitenRobot++;
        if (!Bitti) bekleme = yeniRobotBekleme;
    }

    private int YakinYuva(Vector2 yer)
    {
        int bulunan = -1;
        float enYakin = oturmaMesafesi;
        for (int i = 0; i < PilSayisi; i++)
        {
            float uzaklik = Vector2.Distance(yer, yuvalar[i].Yer);
            if (yuvaDolu[i] || uzaklik > enYakin) continue;
            enYakin = uzaklik;
            bulunan = i;
        }
        return bulunan;
    }

    public override void Iptal() => surukleme.EveGonder();

    protected override void HerKare(float gecenSure)
    {
        if (bekleme <= 0f) return;
        bekleme -= gecenSure;
        if (bekleme <= 0f) YeniRobot();
    }
}
