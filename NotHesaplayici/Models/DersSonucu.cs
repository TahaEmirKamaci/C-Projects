namespace NotHesaplayici.Models;

/// <summary>
/// Hesaplanan ders ortalaması, harf notu ve geçme durumunu taşır.
/// </summary>
public record DersSonucu(string DersAdi, double Ortalama, string HarfNotu, bool GectiMi)
{
    public string DurumMetni => GectiMi ? "GEÇTİ" : "KALDI";
}
