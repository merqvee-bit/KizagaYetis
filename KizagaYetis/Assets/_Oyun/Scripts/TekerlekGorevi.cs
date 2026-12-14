using UnityEngine;

// Görev: tekerleği yuvaya sürükle, sonra üstüne basılı tutup sık.
public class TekerlekGorevi : Gorev
{
    [SerializeField] private int tekerlekPuani = 100; // geçici kural: sıkılan her tekerlek
    [SerializeField] private Tekerlek[] tekerlekler;
    [SerializeField] private Transform[] yuvalar;
    [SerializeField] private float tutmaMesafesi = 0.8f;
    [SerializeField] private float oturmaMesafesi = 0.6f;
    [SerializeField] private float sikmaSuresi = 3f;
    [SerializeField] private float ekranSiniri = 4.8f; // tekerlek kare alanın dışına çıkmasın

    private Tekerlek secili;
    private bool[] yuvaDolu;

    private void Awake()
    {
        yuvaDolu = new bool[yuvalar.Length];
    }

    public override int Puan => SikilanSayisi * tekerlekPuani;

    public override bool Bitti
    {
        get
        {
            foreach (Tekerlek t in tekerlekler)
                if (!t.SikildiMi) return false;
            return true;
        }
    }

    // Skor için: kaç tekerlek tamamen sıkıldı.
    public int SikilanSayisi
    {
        get
        {
            int sayi = 0;
            foreach (Tekerlek t in tekerlekler)
                if (t.SikildiMi) sayi++;
            return sayi;
        }
    }

    // Fareye basıldığı an: en yakın bitmemiş tekerleği seç.
    public override void Bas(Vector2 fare)
    {
        secili = null;
        float enYakin = tutmaMesafesi;
        foreach (Tekerlek t in tekerlekler)
        {
            if (t.SikildiMi) continue;
            float uzaklik = Vector2.Distance(fare, t.transform.position);
            if (uzaklik > enYakin) continue;
            enYakin = uzaklik;
            secili = t;
        }
    }

    // Fare basılı tutulurken her karede.
    public override void Tut(Vector2 fare, float gecenSure)
    {
        if (secili == null) return;
        if (secili.YuvadaMi) Sik(fare, gecenSure);
        else Surukle(fare);
    }

    public override void Birak()
    {
        secili = null;
    }

    private void Sik(Vector2 fare, float gecenSure)
    {
        if (Vector2.Distance(fare, secili.transform.position) > tutmaMesafesi) return;
        secili.Sik(gecenSure / sikmaSuresi);
        if (secili.SikildiMi) secili = null;
    }

    private void Surukle(Vector2 fare)
    {
        fare.x = Mathf.Clamp(fare.x, -ekranSiniri, ekranSiniri);
        fare.y = Mathf.Clamp(fare.y, -ekranSiniri, ekranSiniri);
        secili.transform.position = fare;

        for (int i = 0; i < yuvalar.Length; i++)
        {
            if (yuvaDolu[i]) continue;
            if (Vector2.Distance(fare, yuvalar[i].position) > oturmaMesafesi) continue;
            yuvaDolu[i] = true;
            secili.YuvayaOtur(yuvalar[i].position);
            secili = null; // sıkmak için fareyi bırakıp yeniden basmak gerekir
            return;
        }
    }
}
