using TMPro;
using UnityEngine;

// Biten bölümün özeti; BolumYoneticisi doldurur.
public struct SonucBilgisi
{
    public int bolum;
    public bool kazandi;
    public string baslik;
    public int oyuncaklar, seri, sure, hak; // puanın parçaları
    public int bolumPuani;
}

// Sonuç paneli: puanın nereden geldiğini yazar ve sıradaki adımı sunar.
public class SonucEkrani : MonoBehaviour
{
    [SerializeField] private TMP_Text baslikYazisi;
    [SerializeField] private TMP_Text etiketler; // solda adlar, sağda sayılar; satırlar alt alta denk gelir
    [SerializeField] private TMP_Text degerler;
    [SerializeField] private TMP_Text mesajYazisi;
    [SerializeField] private TMP_Text anaDugmeYazisi;
    [SerializeField] private GameObject yenidenDugmesi;
    [SerializeField] private IsimPaneli isimPaneli; // son bölümden sonra skor tablosu
    [SerializeField] private YildizPatlamasi patlama; // kazanınca başlığın çevresinde büyük yıldız patlaması

    private SonucBilgisi sonuc;

    private bool SonBolum => sonuc.bolum == Akis.BolumSayisi;

    public void Ac(SonucBilgisi bilgi)
    {
        sonuc = bilgi;
        baslikYazisi.text = bilgi.baslik;
        etiketler.text = "Oyuncaklar\nSeri bonusu\nKalan süre\nKalan hak\n<color=#A81E45>Bölüm puanı\nToplam puan</color>";
        int toplam = bilgi.kazandi ? Kayit.Toplam : bilgi.bolumPuani;
        degerler.text = $"{bilgi.oyuncaklar}\n{bilgi.seri}\n{bilgi.sure}\n{bilgi.hak}\n<color=#A81E45>{bilgi.bolumPuani}\n{toplam}</color>";
        if (!bilgi.kazandi)
        {
            etiketler.text = "Oyuncaklar\nSeri bonusu\n<color=#A81E45>Puan</color>";
            degerler.text = $"{bilgi.oyuncaklar}\n{bilgi.seri}\n<color=#A81E45>{bilgi.bolumPuani}</color>";
        }

        // Toplam tabloya hemen yazılır; oyuncu menüye dönse ya da oyunu kapatsa bile skoru kaybolmaz. İsim son bölümden sonra yazılır.
        if (bilgi.kazandi) Kayit.SkoruEkle(Kayit.SonIsim);

        if (!bilgi.kazandi) mesajYazisi.text = "Üzülme, bir daha dene!";
        else mesajYazisi.text = SonBolum ? "Kızak tam zamanında kalktı!" : "Sıradaki bölüm açıldı!";
        if (!bilgi.kazandi) anaDugmeYazisi.text = "Yeniden dene";
        else anaDugmeYazisi.text = SonBolum ? "Skor tablosu" : "Sıradaki bölüm";
        yenidenDugmesi.SetActive(bilgi.kazandi); // kaybedince yeşil düğme zaten bunu yapar
        gameObject.SetActive(true);
        if (bilgi.kazandi && patlama != null) patlama.Patlat();
    }

    // Yeşil düğme: kaybedince aynı bölüm, kazanınca sıradaki adım.
    public void AnaDugme()
    {
        if (!sonuc.kazandi) YenidenOyna();
        else if (!SonBolum) Akis.BolumAc(sonuc.bolum + 1);
        else
        {
            gameObject.SetActive(false);
            isimPaneli.Ac();
        }
    }

    public void YenidenOyna() => Akis.BolumAc(sonuc.bolum, true);

    public void MenuyeDon() => Akis.MenuyeDon();
}
