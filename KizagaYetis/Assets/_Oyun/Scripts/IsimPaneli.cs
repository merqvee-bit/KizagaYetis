using TMPro;
using UnityEngine;

// Son bölümden sonra açılan skor tablosu: ilk 5'e giren oyuncu adını yazar.
public class IsimPaneli : MonoBehaviour
{
    [SerializeField] private SkorTablosu tablo;
    [SerializeField] private GameObject isimSatiri; // kutu ve "Kaydet"; ilk 5'e girmeyince görünmez
    [SerializeField] private TMP_InputField isimKutusu;
    [SerializeField] private TMP_Text mesajYazisi;

    public void Ac()
    {
        gameObject.SetActive(true);
        tablo.Doldur(Kayit.Yaris);
        bool ilkBeste = tablo.VurguluSatir >= 0;
        isimSatiri.SetActive(ilkBeste);
        mesajYazisi.gameObject.SetActive(!ilkBeste);
        mesajYazisi.text = "Toplam puanın: " + Kayit.Toplam + ". İlk 5 için bir daha dene!";
        isimKutusu.text = Kayit.SonIsim;
    }

    // "Kaydet" düğmesi çağırır.
    public void Kaydet()
    {
        Kayit.IsmiDegistir(isimKutusu.text);
        tablo.Doldur(Kayit.Yaris);
        isimSatiri.SetActive(false);
        mesajYazisi.gameObject.SetActive(true);
        mesajYazisi.text = "Tebrikler " + Kayit.SonIsim + ", " + (tablo.VurguluSatir + 1) + ". sıradasın!";
    }

    public void MenuyeDon() => Akis.MenuyeDon();
}
