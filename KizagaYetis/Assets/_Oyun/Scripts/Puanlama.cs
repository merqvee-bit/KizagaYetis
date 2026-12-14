using System.Globalization;
using UnityEngine;

// Puan kuralları tek yerde (PLAN.md bölüm 6). Biten oyunun 300 puanı Gorev'in kendisinde durur.
public static class Puanlama
{
    public const int SaniyePuani = 10;
    public const int HakPuani = 200;
    public const int HizliEllerSaniye = 30; // en az bu kadar süre kala bitiren rozeti alır
    private const int EnUzunSeri = 4;

    // Yakalanmadan art arda biten oyunlar: 1 - 1,1 - 1,2 - 1,3 - 1,4
    public static float Carpan(int seri) => 1f + 0.1f * Mathf.Min(seri, EnUzunSeri);

    public static string CarpanYazisi(int seri) => "x" + Carpan(seri).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');

    public static int SeriBonusu(int oyunPuani, int seri) => Mathf.RoundToInt(oyunPuani * (Carpan(seri) - 1f));

    // Ekranda görünen saniye sayılır: 0:45 yazıyorsa 450 puan.
    public static int SureBonusu(float kalanSure) => Mathf.CeilToInt(kalanSure) * SaniyePuani;
}
