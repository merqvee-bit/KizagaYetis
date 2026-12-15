using UnityEngine;
using UnityEngine.UI;

// Sıra ve adlar Audio/ klasöründeki dosyalarla aynıdır; yeni ses = buraya ad + klasöre aynı adlı dosya.
public enum Ses
{
    Dugme, Puan, Rozet, Seviye, Kaybetti, Uyari, Yakalandi, Olmadi, Kurabiye,
    Tik, Tak, Kurma, Surtme, Pamuk, Nota1, Nota2, Nota3, Nota4, NoelAdimlari
}

// Oyunun bütün müziği ve sesleri. Her sahnede bir tane var; ilk açılan sahneler arasında yaşar, sonrakiler
// müziğini ona devredip silinir. Böylece bölüm değişirken düğme sesi kesilmez, aynı müzik baştan başlamaz.
public class Sesler : MonoBehaviour
{
    private const float DonguSonmeHizi = 8f; // sürtme sesi el durunca saniyenin sekizde birinde susar
    private const float MuzikSusmaHizi = 6f; // Noel Baba görününce bölüm müziği hemen susar
    private const float MuzikDonmeHizi = 1f; // o gidince yavaşça geri gelir

    [SerializeField] private AudioClip muzik; // bu sahnenin müziği
    [SerializeField] private AudioClip[] sesler; // Ses sırasıyla
    [SerializeField, Range(0f, 1f)] private float muzikGucu = 0.08f; // 15 Aralık: kullanıcı bilgisayar sesi %40'ta rahat oynuyordu, hepsi yaklaşık üçte bire indi
    [SerializeField, Range(0f, 1f)] private float sesGucu = 0.18f;
    [SerializeField, Range(0f, 1f)] private float noelGucu = 0.18f; // Noel Baba'nın müziği

    private static Sesler ornek;

    private AudioSource muzikKaynagi;
    private AudioSource sesKaynagi;
    private AudioSource donguKaynagi; // basılı tutulduğu sürece çalan sesler
    private AudioSource noelKaynagi; // Noel Baba gelince bölüm müziğinin yerine çalar
    private bool noelBurada;
    private int sonDonguKaresi;

    public static Ses? SonCalan { get; private set; } // testler bakar

    private void Awake()
    {
        foreach (Button dugme in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            dugme.onClick.AddListener(DugmeSesi);

        if (ornek != null)
        {
            NoelGitti();
            ornek.MuzikCal(muzik);
            Destroy(gameObject);
            return;
        }
        ornek = this;
        DontDestroyOnLoad(gameObject);
        muzikKaynagi = KaynakEkle(true);
        sesKaynagi = KaynakEkle(false);
        donguKaynagi = KaynakEkle(true);
        noelKaynagi = KaynakEkle(false);
        donguKaynagi.volume = 0f;
        MuzikCal(muzik);
    }

    private AudioSource KaynakEkle(bool dongu)
    {
        var kaynak = gameObject.AddComponent<AudioSource>();
        kaynak.playOnAwake = false;
        kaynak.loop = dongu;
        return kaynak;
    }

    private void MuzikCal(AudioClip yeni)
    {
        if (muzikKaynagi.clip == yeni && muzikKaynagi.isPlaying) return;
        muzikKaynagi.clip = yeni;
        muzikKaynagi.volume = muzikGucu;
        muzikKaynagi.Play();
    }

    private static void DugmeSesi() => Cal(Ses.Dugme);

    // Tek seferlik ses. Sahnede Sesler yoksa sessizce geçer.
    public static void Cal(Ses ses)
    {
        SonCalan = ses;
        if (ornek != null) ornek.sesKaynagi.PlayOneShot(ornek.sesler[(int)ses], ornek.sesGucu);
    }

    // Hareket sürdükçe her karede çağrılır (boyama, ovma, doldurma); çağrılmayınca ses kendiliğinden söner.
    public static void Surdur(Ses ses, float perde = 1f)
    {
        SonCalan = ses;
        if (ornek == null) return;
        AudioSource kaynak = ornek.donguKaynagi;
        AudioClip klip = ornek.sesler[(int)ses];
        if (kaynak.clip != klip) kaynak.clip = klip;
        if (!kaynak.isPlaying) kaynak.Play();
        kaynak.pitch = perde;
        kaynak.volume = ornek.sesGucu;
        ornek.sonDonguKaresi = Time.frameCount;
    }

    // Noel Baba'nın müziği: uyarıyla başlar, 2. saniyede (bakınca) "dan!" der, o gidene kadar sürer. Bu sırada bölüm müziği susar.
    public static void NoelGeldi()
    {
        SonCalan = Ses.Uyari;
        if (ornek == null) return;
        ornek.noelBurada = true;
        ornek.noelKaynagi.clip = ornek.sesler[(int)Ses.Uyari];
        ornek.noelKaynagi.volume = ornek.noelGucu;
        ornek.noelKaynagi.Play();
        ornek.noelKaynagi.PlayOneShot(ornek.sesler[(int)Ses.NoelAdimlari]); // gerçek ayak sesi ve çıngırak, müziğin vuruşlarında
    }

    public static void NoelGitti()
    {
        if (ornek != null) ornek.noelBurada = false;
    }

    // Oyun duraklayınca Noel Baba'nın müziği de beklesin ki devam edince "dan!" yine tam bakarken gelsin.
    public static void NoelDuraklat(bool duraklat)
    {
        if (ornek == null) return;
        if (duraklat) ornek.noelKaynagi.Pause();
        else ornek.noelKaynagi.UnPause();
    }

    private void Update()
    {
        float gecen = Time.unscaledDeltaTime;
        muzikKaynagi.volume = Mathf.MoveTowards(muzikKaynagi.volume, noelBurada ? 0f : muzikGucu,
            (noelBurada ? MuzikSusmaHizi : MuzikDonmeHizi) * muzikGucu * gecen);
        if (!noelBurada && noelKaynagi.isPlaying)
        {
            noelKaynagi.volume = Mathf.MoveTowards(noelKaynagi.volume, 0f, 3f * noelGucu * gecen);
            if (noelKaynagi.volume <= 0f) noelKaynagi.Stop();
        }

        if (!donguKaynagi.isPlaying || Time.frameCount - sonDonguKaresi <= 2) return;
        donguKaynagi.volume = Mathf.MoveTowards(donguKaynagi.volume, 0f, DonguSonmeHizi * Time.unscaledDeltaTime);
        if (donguKaynagi.volume <= 0f) donguKaynagi.Stop();
    }
}
