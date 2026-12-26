using NotHesaplayici.Models;

namespace NotHesaplayici.Interfaces;

/// <summary>
/// Ders notlarından ağırlıklı ortalama ve sonuç üretme sözleşmesi.
/// </summary>
public interface INotHesaplamaServisi
{
    DersSonucu Hesapla(string dersAdi, IReadOnlyList<NotKalemi> notlar);
}
