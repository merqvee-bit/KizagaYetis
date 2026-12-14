using UnityEngine;
using UnityEngine.UI;

// Ses düğmesi: oyunun bütün sesini açar ya da kapatır ve seçimi hatırlar. Kapalıyken çizimi değişir.
public class SesDugmesi : MonoBehaviour
{
    private const string KayitAnahtari = "SesAcik";

    [SerializeField] private Image simge;
    [SerializeField] private Sprite acikResmi;
    [SerializeField] private Sprite kapaliResmi;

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
        PlayerPrefs.Save();
        Uygula();
    }

    private void Uygula()
    {
        AudioListener.volume = SesAcik ? 1f : 0f;
        simge.sprite = SesAcik ? acikResmi : kapaliResmi;
        simge.rectTransform.sizeDelta = simge.sprite.rect.size / 2f; // çizimler 2 kat çözünürlükte
    }
}
