using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// İlk 5 skoru satırlara yazar. Ana menüde ve son bölümden sonra aynı tablo kullanılır.
public class SkorTablosu : MonoBehaviour
{
    [SerializeField] private Image[] zeminler;
    [SerializeField] private TMP_Text[] isimler;
    [SerializeField] private TMP_Text[] puanlar;
    [SerializeField] private Color normalRenk = Color.white;
    [SerializeField] private Color vurguRengi = Color.yellow;

    public int VurguluSatir { get; private set; } = -1;

    private void OnEnable() => Doldur(-1);

    // vurguluYaris: oyuncunun az önce kazandığı satır renkli görünür (-1 = hiçbiri).
    public void Doldur(int vurguluYaris)
    {
        List<SkorSatiri> satirlar = Kayit.Skorlar();
        VurguluSatir = satirlar.FindIndex(s => s.yaris == vurguluYaris);
        for (int i = 0; i < isimler.Length; i++)
        {
            bool dolu = i < satirlar.Count;
            isimler[i].text = dolu ? satirlar[i].isim : "-";
            puanlar[i].text = dolu ? satirlar[i].skor.ToString() : "";
            zeminler[i].color = i == VurguluSatir ? vurguRengi : normalRenk;
        }
    }
}
