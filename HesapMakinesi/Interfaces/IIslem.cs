namespace HesapMakinesi.Interfaces;

/// <summary>
/// İki sayı üzerinde çalışan matematiksel işlem sözleşmesi.
/// </summary>
public interface IIslem
{
    int Kod { get; }
    string Ad { get; }
    string SonucBasligi { get; }
    decimal Hesapla(decimal sayi1, decimal sayi2);
}
