using NotHesaplayici.Interfaces;
using NotHesaplayici.Models;

namespace NotHesaplayici.Services;

public class NotHesaplamaServisi : INotHesaplamaServisi
{
    private readonly IHarfNotuBelirleyici _harfBelirleyici;

    public NotHesaplamaServisi(IHarfNotuBelirleyici harfBelirleyici)
    {
        _harfBelirleyici = harfBelirleyici;
    }

    public DersSonucu Hesapla(string dersAdi, IReadOnlyList<NotKalemi> notlar)
    {
        if (notlar.Count == 0)
            throw new ArgumentException("En az bir not girilmelidir.", nameof(notlar));

        int toplamYuzde = notlar.Sum(n => n.Yuzde);
        if (toplamYuzde != 100)
            throw new ArgumentException($"Yüzdelerin toplamı 100 olmalıdır (Mevcut: {toplamYuzde}).", nameof(notlar));

        double ortalama = notlar.Sum(n => n.Puan * n.Yuzde / 100.0);
        string harfNotu = _harfBelirleyici.HarfNotuBul(ortalama);
        bool gectiMi = harfNotu != "FF";

        return new DersSonucu(dersAdi, ortalama, harfNotu, gectiMi);
    }
}
