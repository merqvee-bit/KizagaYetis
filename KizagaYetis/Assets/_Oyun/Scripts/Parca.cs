using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public enum Sekil { Kare, Daire, Kutu } // Kutu = köşeleri yuvarlak dikdörtgen

// Bir oyunun tek çizimi: hangi resim, pencerenin ortasına göre nerede, ne boyda.
[Serializable]
public class GorevCizimi
{
    public string ad;
    public Sprite resim;
    public bool yeriVar; // Yerlesim.json'da satırı var mı
    public Vector2 yer;
    public Vector2 boyut;
}

// Çizim gelmeyen parçalar ve yazılar için ortak malzeme.
[Serializable]
public class TemelSekiller
{
    public Sprite kare;
    public Sprite daire;
    public Sprite kutu;
    public TMP_FontAsset font;
}

// Oyun penceresindeki tek bir parça (vagon, pil, nokta...). Ölçüler gorevler.ai ölçüsüdür: pencere 900 x 500.
public class Parca
{
    public readonly Transform Kok;
    public readonly Vector2 Boyut;
    private readonly bool yuvarlak;
    private readonly SortingGroup grup; // parçanın üstündeki yazı ve şekiller onunla birlikte öne gelir

    public Parca(string ad, Transform ust, Vector2 yer, Vector2 boyut, int sira, bool yuvarlak)
    {
        Kok = new GameObject(ad).transform;
        Kok.SetParent(ust, false);
        Kok.localPosition = yer;
        Boyut = boyut;
        this.yuvarlak = yuvarlak;
        grup = Kok.gameObject.AddComponent<SortingGroup>();
        grup.sortingOrder = sira;
    }

    public Vector2 Yer
    {
        get => Kok.localPosition;
        set => Kok.localPosition = value;
    }

    public float Aci
    {
        get => Kok.localEulerAngles.z;
        set => Kok.localRotation = Quaternion.Euler(0f, 0f, value);
    }

    public int Sira
    {
        get => grup.sortingOrder;
        set => grup.sortingOrder = value;
    }

    public bool Gorunur
    {
        get => Kok.gameObject.activeSelf;
        set => Kok.gameObject.SetActive(value);
    }

    // Nokta bu parçanın üstünde mi? Parça döndürülmüşse de doğru çalışır.
    public bool Icinde(Vector2 nokta, float pay = 0f)
    {
        Vector2 fark = Quaternion.Inverse(Kok.localRotation) * (nokta - Yer);
        float x = fark.x / (Boyut.x / 2f + pay);
        float y = fark.y / (Boyut.y / 2f + pay);
        return yuvarlak ? x * x + y * y <= 1f : Mathf.Abs(x) <= 1f && Mathf.Abs(y) <= 1f;
    }

    public void Saydamlik(float alfa)
    {
        foreach (SpriteRenderer resim in Kok.GetComponentsInChildren<SpriteRenderer>(true))
        {
            Color renk = resim.color;
            renk.a = alfa;
            resim.color = renk;
        }
    }
}
