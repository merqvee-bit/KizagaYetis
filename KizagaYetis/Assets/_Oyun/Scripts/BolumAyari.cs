using UnityEngine;

// Bir bölümün sayıları ve hikâyesi: Assets/_Oyun/Ayarlar/Bolum1, Bolum2, Bolum3.
// Inspector'dan değiştirilir; sahne yeniden kurulunca kaybolmaz.
public class BolumAyari : ScriptableObject
{
    public int no = 1;
    public string ad;

    [Header("Zorluk")]
    public float sure = 120f; // saniye
    public int hak = 2;       // bağışlanan yakalanma
    public float noelEnAzAra = 3f; // Noel Baba iki geliş arasında en az bu kadar uzakta kalır
    public float noelEnCokAra = 7f;

    [Header("Hikâye")]
    [TextArea] public string hikaye;
    [TextArea] public string sonHikaye; // sadece son bölümde: hediyeyi verme karesi

    public string Baslik => no + ". Bölüm: " + ad;
}
