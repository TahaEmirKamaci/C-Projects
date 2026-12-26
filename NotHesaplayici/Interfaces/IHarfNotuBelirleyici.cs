namespace NotHesaplayici.Interfaces;

/// <summary>
/// Sayısal ortalamayı harf notuna çevirme sözleşmesi.
/// </summary>
public interface IHarfNotuBelirleyici
{
    string HarfNotuBul(double ortalama);
}
