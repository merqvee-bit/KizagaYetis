using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ana menü sahnesi: bölüm seçimi, skorlar ve rozetler panellerini açar. Bölümler sırayla açılır.
public class AnaMenu : MonoBehaviour
{
    [SerializeField] private GameObject bolumPaneli;
    [SerializeField] private GameObject skorPaneli;
    [SerializeField] private GameObject rozetPaneli;

    [Header("Bölüm kartları (1, 2, 3)")]
    [SerializeField] private Button[] kartlar;
    [SerializeField] private GameObject[] kilitler; // kartın üstünü örten kilitli çizim
    [SerializeField] private TMP_Text[] kartPuanlari;

    public void BolumleriAc()
    {
        for (int i = 0; i < kartlar.Length; i++)
        {
            int no = i + 1;
            bool acik = no <= Kayit.AcikBolum;
            int puan = Kayit.EnIyiPuan(no);
            kartlar[i].interactable = acik;
            kilitler[i].SetActive(!acik);
            kartPuanlari[i].text = puan > 0 ? puan + " puan" : "Oyna!"; // kilitliyse kilit çizimi üstünü örter
        }
        bolumPaneli.SetActive(true);
    }

    public void SkorlariAc() => skorPaneli.SetActive(true);

    public void RozetleriAc() => rozetPaneli.SetActive(true);

    public void Geri()
    {
        bolumPaneli.SetActive(false);
        skorPaneli.SetActive(false);
        rozetPaneli.SetActive(false);
    }

    public void BolumSec(int no) => Akis.BolumAc(no);
}
