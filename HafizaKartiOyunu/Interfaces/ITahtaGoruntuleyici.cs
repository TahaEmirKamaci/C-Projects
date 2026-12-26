using HafizaKartiOyunu.Models;

namespace HafizaKartiOyunu.Interfaces;

/// <summary>
/// Oyun tahtasını ve oyun sonu istatistiklerini ekrana basma sözleşmesi.
/// </summary>
public interface ITahtaGoruntuleyici
{
    void TahtayiYazdir(IReadOnlyList<Kart> kartlar, string? baslik = null);
    void OyunSonuYazdir(int toplamAdim, TimeSpan gecenSure);
}
