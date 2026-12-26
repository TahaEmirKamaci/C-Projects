namespace HafizaKartiOyunu.Interfaces;

/// <summary>
/// Kullanıcıdan geçerli kart numarası alma sözleşmesi.
/// </summary>
public interface IGirdiServisi
{
    int KartNumarasiOku(string ilkMesaj, int min, int max);
}
