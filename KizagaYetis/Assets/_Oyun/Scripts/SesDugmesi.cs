using UnityEngine;
using UnityEngine.UI;

// Ses düğmesi: oyunun bütün sesini açar ya da kapatır ve seçimi hatırlar.
// "Ses kapalı" çizimi gelene kadar kapalıyken düğme soluk görünür.
public class SesDugmesi : MonoBehaviour
{
    private const string KayitAnahtari = "SesAcik";

    [SerializeField] private Image simge;
    [SerializeField] private Color kapaliRenk = new Color(1f, 1f, 1f, 0.45f);

    public bool SesAcik { get; private set; }

    private void Awake()
    {
        SesAcik = PlayerPrefs.GetInt(KayitAnahtari, 1) == 1;
        Uygula();
    }

    // Düğme çağırır.
    public void Degistir()
    {
        SesAcik = !SesAcik;
        PlayerPrefs.SetInt(KayitAnahtari, SesAcik ? 1 : 0);
        Uygula();
    }

    private void Uygula()
    {
        AudioListener.volume = SesAcik ? 1f : 0f;
        simge.color = SesAcik ? Color.white : kapaliRenk;
    }
}
