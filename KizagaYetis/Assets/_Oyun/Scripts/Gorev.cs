using UnityEngine;

// Bütün mini oyunların ortak kalıbı. BolumYoneticisi fareyi seçili göreve bu üç metotla iletir.
public abstract class Gorev : MonoBehaviour
{
    public abstract bool Bitti { get; }
    public abstract int Puan { get; }

    public abstract void Bas(Vector2 fare);                  // fareye basıldığı an
    public abstract void Tut(Vector2 fare, float gecenSure); // basılı tutulurken her karede
    public abstract void Birak();                            // bırakınca ya da Noel Baba bakınca
}
