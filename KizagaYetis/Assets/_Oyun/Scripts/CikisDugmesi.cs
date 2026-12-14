using UnityEngine;

// "Çıkış" düğmesi. Tarayıcıda oyunu kapatmak olmadığı için orada görünmez.
public class CikisDugmesi : MonoBehaviour
{
    private void Awake()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer) gameObject.SetActive(false);
    }

    public void Cik()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
