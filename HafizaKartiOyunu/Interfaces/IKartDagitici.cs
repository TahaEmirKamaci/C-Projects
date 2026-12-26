using HafizaKartiOyunu.Models;

namespace HafizaKartiOyunu.Interfaces;

/// <summary>
/// Kart sembollerini rastgele dağıtarak oyun tahtası oluşturma sözleşmesi.
/// </summary>
public interface IKartDagitici
{
    IReadOnlyList<Kart> KartlariOlustur();
}
