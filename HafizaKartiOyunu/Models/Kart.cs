namespace HafizaKartiOyunu.Models;

/// <summary>
/// Oyun tahtasındaki tek bir hafıza kartını temsil eder.
/// </summary>
public class Kart
{
    public int Numara { get; }
    public char Sembol { get; }
    public bool GeciciAcik { get; set; }
    public bool Eslesmis { get; set; }

    public bool GorunurMu => GeciciAcik || Eslesmis;

    public Kart(int numara, char sembol)
    {
        Numara = numara;
        Sembol = sembol;
    }
}
