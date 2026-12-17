using UnityEngine;
using UnityEngine.UI;

// Kar tanesi ya da parıltı yıldızı gibi küçük bir resim. Üst nesne arayüzdeyse Image, dünyadaysa SpriteRenderer olur;
// KarYagisi ve YildizPatlamasi ikisinde de aynı kodla çalışır. Boy, üst nesnenin ölçüsüyle verilir (arayüzde piksel, dünyada birim).
public class Tane
{
    public readonly Transform yer;
    private readonly SpriteRenderer resim;
    private readonly Image arayuzResmi;
    private readonly float birBoy; // ölçek 1 iken boyu

    public Tane(Transform ust, Sprite sprite, int sira, bool maskeIcinde)
    {
        if (ust is RectTransform)
        {
            var nesne = new GameObject("Tane", typeof(RectTransform), typeof(Image));
            yer = nesne.transform;
            yer.SetParent(ust, false);
            ((RectTransform)yer).sizeDelta = new Vector2(100f, 100f);
            arayuzResmi = nesne.GetComponent<Image>();
            arayuzResmi.sprite = sprite;
            arayuzResmi.raycastTarget = false; // tıklamayı tutmasın
            birBoy = 100f;
        }
        else
        {
            var nesne = new GameObject("Tane");
            yer = nesne.transform;
            yer.SetParent(ust, false);
            resim = nesne.AddComponent<SpriteRenderer>();
            resim.sprite = sprite;
            resim.sortingOrder = sira;
            if (maskeIcinde) resim.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            birBoy = sprite != null ? sprite.bounds.size.x : 1f;
        }
    }

    public Color Renk
    {
        set
        {
            if (resim != null) resim.color = value;
            else arayuzResmi.color = value;
        }
    }

    public void Yerlestir(Vector2 konum, float boy, float aci)
    {
        yer.localPosition = konum;
        float olcek = boy / birBoy;
        yer.localScale = new Vector3(olcek, olcek, 1f);
        yer.localRotation = Quaternion.Euler(0f, 0f, aci);
    }
}
