using UnityEngine;

// Göz bebeklerini arada bir sağa sola kaydırır. Sadece görünüş; oyunun kurallarına karışmaz.
public class GozHareketi : MonoBehaviour
{
    [SerializeField] private Transform bebekler; // sadece göz bebeklerinin olduğu resim
    [SerializeField] private float enSol = -0.4f; // çizimdeki yerine göre en fazla kayma
    [SerializeField] private float enSag = 0f;
    [SerializeField] private float enAzBekleme = 0.7f;
    [SerializeField] private float enCokBekleme = 2.5f;
    [SerializeField] private float hiz = 2.5f;

    // Oyunun zarından (UnityEngine.Random) ayrı; Noel Baba'nın sürelerini etkilemesin.
    private readonly System.Random zar = new System.Random();
    private float hedef;
    private float bekleme;

    private void Update()
    {
        bekleme -= Time.deltaTime;
        if (bekleme <= 0f)
        {
            hedef = Mathf.Lerp(enSol, enSag, (float)zar.NextDouble());
            bekleme = Mathf.Lerp(enAzBekleme, enCokBekleme, (float)zar.NextDouble());
        }

        Vector3 yer = bebekler.localPosition;
        yer.x = Mathf.MoveTowards(yer.x, hedef, hiz * Time.deltaTime);
        bebekler.localPosition = yer;
    }
}
