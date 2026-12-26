namespace NotHesaplayici.Interfaces;

/// <summary>
/// Konsoldan doğrulanmış metin ve sayısal girdi alma sözleşmesi.
/// </summary>
public interface IGirdiServisi
{
    string SecimAl(string mesaj, params string[] gecerliSecimler);
    string MetinAl(string mesaj);
    double SayiAl(string mesaj, double min, double max);
}
