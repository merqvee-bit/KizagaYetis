using System;
using System.Collections.Generic;
using UnityEngine;

// Dokuz oyunun kurulduğu dört hareket. Oyunlar bunları kullanır, kural ve görünüşü kendileri ekler.

// 1) Sürükle-bırak: robot pili, tren, fiyonk.
public class Surukleme
{
    private const float KimildamaEsigi = 10f; // bundan az oynarsa sürükleme değil, tıklama sayılır
    private const int EldekiSira = 80;        // tutulan parça hepsinin önünde görünür

    private Vector2 basisYeri;
    private Vector2 tutmaFarki;
    private Vector2 ev;
    private int eskiSira;

    public Parca Elde { get; private set; }
    public bool Kimildadi { get; private set; }

    public void Al(Parca parca, Vector2 fare)
    {
        Elde = parca;
        Kimildadi = false;
        basisYeri = fare;
        ev = parca.Yer;
        tutmaFarki = ev - fare;
        eskiSira = parca.Sira;
        parca.Sira = EldekiSira;
    }

    public void Tasi(Vector2 fare)
    {
        if (Elde == null) return;
        if (Vector2.Distance(fare, basisYeri) > KimildamaEsigi) Kimildadi = true;
        if (Kimildadi) Elde.Yer = OyunPenceresi.IceriAl(fare + tutmaFarki);
    }

    // Parçayı elden çıkarır ve geri verir; nereye konacağına oyun karar verir.
    public Parca Birak()
    {
        Parca parca = Elde;
        if (parca != null) parca.Sira = eskiSira;
        Elde = null;
        return parca;
    }

    // Parça alındığı yere döner.
    public void EveGonder()
    {
        Parca parca = Birak();
        if (parca != null) parca.Yer = ev;
    }
}

public enum TikSonucu { Bos, Dogru, Yanlis }

// 2) Sırayla tıkla: dikme, ksilofon, kutu kapakları.
public class SiraliTiklama
{
    private readonly IReadOnlyList<Parca> parcalar;
    private readonly IReadOnlyList<int> sira; // hangi adımda hangi parçaya basılacak
    private readonly float pay;

    public int Adim { get; private set; }
    public bool Bitti => Adim >= sira.Count;
    public int Beklenen => sira[Adim];

    public SiraliTiklama(IReadOnlyList<Parca> parcalar, IReadOnlyList<int> sira, float pay = 0f)
    {
        this.parcalar = parcalar;
        this.sira = sira;
        this.pay = pay;
    }

    // Farenin altındaki görünen parça; yoksa -1. Üst üste gelirse ortası en yakın olan.
    public int Alttaki(Vector2 fare)
    {
        int bulunan = -1;
        float enYakin = float.MaxValue;
        for (int i = 0; i < parcalar.Count; i++)
        {
            if (!parcalar[i].Gorunur || !parcalar[i].Icinde(fare, pay)) continue;
            float uzaklik = Vector2.Distance(fare, parcalar[i].Yer);
            if (uzaklik >= enYakin) continue;
            enYakin = uzaklik;
            bulunan = i;
        }
        return bulunan;
    }

    public TikSonucu Tikla(Vector2 fare)
    {
        int basilan = Alttaki(fare);
        if (basilan < 0 || Bitti) return TikSonucu.Bos;
        if (basilan != Beklenen) return TikSonucu.Yanlis;
        Adim++;
        return TikSonucu.Dogru;
    }
}

// 3) Basılı tutup gezdir: boyama, kızak parlatma.
public class Gezdirme
{
    private Vector2 son;

    public bool Basili { get; private set; }

    public void Basla(Vector2 fare)
    {
        Basili = true;
        son = fare;
    }

    // Farenin geçtiği yolu küçük adımlara böler; hızlı harekette arada boşluk kalmaz.
    public void Gez(Vector2 fare, float adim, Action<Vector2, float> nokta)
    {
        if (!Basili) return;
        float yol = Vector2.Distance(son, fare);
        int sayi = Mathf.Max(1, Mathf.CeilToInt(yol / adim));
        for (int i = 1; i <= sayi; i++) nokta(Vector2.Lerp(son, fare, (float)i / sayi), yol / sayi);
        son = fare;
    }

    public void Birak()
    {
        Basili = false;
    }
}

// 4) Basılı tut / çevir: pamuk (ne kadar tutuldu), kurma (ne kadar döndü).
public class BasiliTutma
{
    private Vector2 son;

    public bool Basili { get; private set; }

    public void Basla(Vector2 fare)
    {
        Basili = true;
        son = fare;
    }

    // Merkezin çevresinde saat yönünde kaç derece dönüldü. Ters yön eksi gelir.
    public float Don(Vector2 fare, Vector2 merkez, float enAzUzaklik)
    {
        if (!Basili) return 0f;
        Vector2 once = son - merkez;
        Vector2 simdi = fare - merkez;
        son = fare;
        if (once.magnitude < enAzUzaklik || simdi.magnitude < enAzUzaklik) return 0f; // tam ortada açı anlamsız
        return -Vector2.SignedAngle(once, simdi);
    }

    public void Birak()
    {
        Basili = false;
    }
}
