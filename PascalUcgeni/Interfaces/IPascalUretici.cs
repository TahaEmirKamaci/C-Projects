using System.Numerics;

namespace PascalUcgeni.Interfaces;

/// <summary>
/// Belirtilen satır sayısına göre Pascal üçgeni değerlerini üretme sözleşmesi.
/// </summary>
public interface IPascalUretici
{
    IReadOnlyList<IReadOnlyList<BigInteger>> SatirlariUret(int satirSayisi);
}
