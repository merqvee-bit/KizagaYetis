using TMPro;
using UnityEngine;

// Tek bir rozet (sonuç ekranında ve menüdeki Rozetler panelinde): kazanıldıysa canlı, değilse soluk çizimi görünür.
public class RozetGosterimi : MonoBehaviour
{
    [SerializeField] private Rozet rozet;
    [SerializeField] private GameObject canli;
    [SerializeField] private GameObject soluk;
    [SerializeField] private TMP_Text durumYazisi; // "Kazanıldı!" / "Henüz yok"; olmayabilir

    private void OnEnable()
    {
        bool var = Kayit.RozetVar(rozet);
        canli.SetActive(var);
        soluk.SetActive(!var);
        if (durumYazisi != null) durumYazisi.text = var ? "Kazanıldı!" : "Henüz yok";
    }
}
