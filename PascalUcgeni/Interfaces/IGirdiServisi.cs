namespace PascalUcgeni.Interfaces;

/// <summary>
/// Konsoldan menü komutu ve satır sayısı okuma sözleşmesi.
/// </summary>
public interface IGirdiServisi
{
    string KomutOku(string mesaj);
    int? SatirSayisiOku(string mesaj);
}
