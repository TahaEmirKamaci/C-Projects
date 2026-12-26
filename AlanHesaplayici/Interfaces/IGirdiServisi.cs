namespace AlanHesaplayici.Interfaces;

/// <summary>
/// Kullanıcıdan doğrulanmış girdi alma sözleşmesi.
/// </summary>
public interface IGirdiServisi
{
    int OkuSecim(string mesaj, int min, int max);
    double OkuPozitifSayi(string mesaj);
}
