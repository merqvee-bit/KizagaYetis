using System;
using TMPro;
using UnityEngine;

// Bölümün başındaki hikâye karesi; son bölümün sonunda da hediyeyi verme karesi.
public class HikayePaneli : MonoBehaviour
{
    [SerializeField] private TMP_Text baslikYazisi;
    [SerializeField] private TMP_Text hikayeYazisi;
    [SerializeField] private TMP_Text dugmeYazisi;
    [SerializeField] private GameObject acilisResmi;
    [SerializeField] private GameObject sonResmi; // sadece son bölümde var
    [SerializeField] private GameObject zorlukUyarisi; // 2. ve 3. bölümde "Noel Baba artık daha sık bakıyor!"; son karede gizli

    private Action devamEdince;

    public void Ac(bool son, string baslik, string hikaye, string dugme, Action devamEdince)
    {
        this.devamEdince = devamEdince;
        baslikYazisi.text = baslik;
        hikayeYazisi.text = hikaye;
        dugmeYazisi.text = dugme;
        acilisResmi.SetActive(!son);
        if (sonResmi != null) sonResmi.SetActive(son);
        if (zorlukUyarisi != null) zorlukUyarisi.SetActive(!son);
        gameObject.SetActive(true);
    }

    // Paneldeki düğme çağırır.
    public void Devam()
    {
        gameObject.SetActive(false);
        devamEdince();
    }
}
