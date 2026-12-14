using UnityEngine.SceneManagement;

// Sahneler arası geçiş: Menu, Bolum1, Bolum2, Bolum3.
public static class Akis
{
    public const int BolumSayisi = 3;

    // "Yeniden oyna" hikâyeyi bir daha göstermez. Bölüm açılınca okunur ve sıfırlanır.
    public static bool HikayeyiAtla;

    public static void MenuyeDon() => SceneManager.LoadScene("Menu");

    public static void BolumAc(int no, bool hikayeyiAtla = false)
    {
        HikayeyiAtla = hikayeyiAtla;
        SceneManager.LoadScene("Bolum" + no);
    }
}
