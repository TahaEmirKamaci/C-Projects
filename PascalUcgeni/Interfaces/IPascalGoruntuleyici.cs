using System.Numerics;

namespace PascalUcgeni.Interfaces;

/// <summary>
/// Üretilen Pascal üçgeni satırlarını ekrana basma sözleşmesi.
/// </summary>
public interface IPascalGoruntuleyici
{
    void Yazdir(IReadOnlyList<IReadOnlyList<BigInteger>> satirlar);
}
