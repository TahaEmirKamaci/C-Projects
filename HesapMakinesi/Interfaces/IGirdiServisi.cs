namespace HesapMakinesi.Interfaces;

/// <summary>
/// Konsoldan menü seçimi ve sayı okuma sözleşmesi.
/// </summary>
public interface IGirdiServisi
{
    int SecimOku(string mesaj, int min, int max);
    decimal SayiOku(string mesaj);
}
