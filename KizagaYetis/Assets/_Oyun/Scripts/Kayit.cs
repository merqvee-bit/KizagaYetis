using System;
using System.Collections.Generic;
using UnityEngine;

public enum Rozet { GorunmezElf, HizliEller, PaylasanKalp }

[Serializable]
public class SkorSatiri
{
    public string isim;
    public int skor;
    public int yaris; // hangi yarışın skoru; aynı yarış tabloya iki kez girmesin
}

// Bilgisayarda saklanan her şey (PlayerPrefs): açık bölüm, bölüm puanları, rozetler, ilk 5 skor.
// "Yarış" = 1. bölümden 3. bölüme bir tur. 1. bölümü bitirmek yeni yarış açar.
// Her kazanılan bölümden sonra yarışın o anki toplamı tabloya yazılır; yarış sürdükçe aynı satır büyür.
public static class Kayit
{
    public const int TabloBoyu = 5;
    public const int IsimBoyu = 10;
    public const string VarsayilanIsim = "Elf";

    // Testler buraya başka bir ad yazar; böylece oyuncunun gerçek kaydına dokunmazlar.
    public static string OnEk = "";

    [Serializable]
    private class Tablo { public List<SkorSatiri> satirlar = new List<SkorSatiri>(); }

    private static int Oku(string ad, int yoksa) => PlayerPrefs.GetInt(OnEk + ad, yoksa);
    private static void Yaz(string ad, int deger) => PlayerPrefs.SetInt(OnEk + ad, deger);

    // --- Bölümler ---

    public static int AcikBolum => Oku("AcikBolum", 1);
    public static int Yaris => Oku("Yaris", 0);
    public static int BolumPuani(int no) => Oku("BolumPuani" + no, 0);

    // Kartlarda görünen: o bölümün bütün yarışlardaki en iyi puanı. Yeni yarış bunu silmez.
    public static int EnIyiPuan(int no) => Mathf.Max(Oku("EnIyi" + no, 0), BolumPuani(no));

    public static int Toplam
    {
        get
        {
            int toplam = 0;
            for (int no = 1; no <= Akis.BolumSayisi; no++) toplam += BolumPuani(no);
            return toplam;
        }
    }

    // Bölüm kazanılınca: sıradaki bölüm açılır, puan yarışa yazılır. Tekrar oynanan bölümde iyi olan puan kalır.
    public static void BolumuKaydet(int no, int puan)
    {
        Yaz("EnIyi" + no, Mathf.Max(puan, EnIyiPuan(no)));
        if (no == 1)
        {
            Yaz("Yaris", Yaris + 1);
            for (int i = 2; i <= Akis.BolumSayisi; i++) Yaz("BolumPuani" + i, 0);
            Yaz("BolumPuani1", puan);
        }
        else Yaz("BolumPuani" + no, Mathf.Max(puan, BolumPuani(no)));
        Yaz("AcikBolum", Mathf.Max(AcikBolum, Mathf.Min(no + 1, Akis.BolumSayisi)));
        PlayerPrefs.Save();
    }

    // --- Rozetler ---

    public static bool RozetVar(Rozet rozet) => Oku("Rozet" + rozet, 0) == 1;

    // İlk kez kazanılıyorsa true döner.
    public static bool RozetKazan(Rozet rozet)
    {
        if (RozetVar(rozet)) return false;
        Yaz("Rozet" + rozet, 1);
        PlayerPrefs.Save();
        return true;
    }

    // --- Skor tablosu ---

    public static string SonIsim => PlayerPrefs.GetString(OnEk + "SonIsim", VarsayilanIsim);

    public static List<SkorSatiri> Skorlar()
    {
        string metin = PlayerPrefs.GetString(OnEk + "Skorlar", "");
        return string.IsNullOrEmpty(metin) ? new List<SkorSatiri>() : JsonUtility.FromJson<Tablo>(metin).satirlar;
    }

    // Şu anki yarışın toplamını tabloya koyar. Eşitlikte önce yapılan üstte kalır. İlk 5'e girdiyse true.
    public static bool SkoruEkle(string isim)
    {
        List<SkorSatiri> satirlar = Skorlar();
        int skor = Toplam;
        SkorSatiri eski = satirlar.Find(s => s.yaris == Yaris);
        if (eski != null && eski.skor >= skor) return true;
        if (eski != null) satirlar.Remove(eski);

        int yer = 0;
        while (yer < satirlar.Count && satirlar[yer].skor >= skor) yer++;
        if (yer >= TabloBoyu) return false;
        satirlar.Insert(yer, new SkorSatiri { isim = isim, skor = skor, yaris = Yaris });
        if (satirlar.Count > TabloBoyu) satirlar.RemoveRange(TabloBoyu, satirlar.Count - TabloBoyu);
        SkorlariYaz(satirlar);
        return true;
    }

    // Oyuncu adını yazınca bu yarışın satırı değişir.
    public static void IsmiDegistir(string isim)
    {
        isim = (isim ?? "").Trim();
        if (isim == "") isim = VarsayilanIsim;
        if (isim.Length > IsimBoyu) isim = isim.Substring(0, IsimBoyu);
        PlayerPrefs.SetString(OnEk + "SonIsim", isim);

        List<SkorSatiri> satirlar = Skorlar();
        SkorSatiri satir = satirlar.Find(s => s.yaris == Yaris);
        if (satir != null) satir.isim = isim;
        SkorlariYaz(satirlar);
    }

    private static void SkorlariYaz(List<SkorSatiri> satirlar)
    {
        PlayerPrefs.SetString(OnEk + "Skorlar", JsonUtility.ToJson(new Tablo { satirlar = satirlar }));
        PlayerPrefs.Save();
    }

    // Her şeyi siler (editör menüsü ve testler kullanır). Ses tercihi kalır.
    public static void Sifirla()
    {
        foreach (string ad in new[] { "AcikBolum", "Yaris", "Skorlar", "SonIsim" }) PlayerPrefs.DeleteKey(OnEk + ad);
        for (int no = 1; no <= Akis.BolumSayisi; no++)
        {
            PlayerPrefs.DeleteKey(OnEk + "BolumPuani" + no);
            PlayerPrefs.DeleteKey(OnEk + "EnIyi" + no);
        }
        foreach (Rozet rozet in Enum.GetValues(typeof(Rozet))) PlayerPrefs.DeleteKey(OnEk + "Rozet" + rozet);
        PlayerPrefs.Save();
    }
}
