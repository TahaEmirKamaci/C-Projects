namespace AlanHesaplayici.Interfaces;

/// <summary>
/// Geometrik şekiller için ortak alan ve çevre hesaplama sözleşmesi.
/// </summary>
public interface ISekil
{
    string Ad { get; }
    double AlanHesapla();
    double CevreHesapla();
}
