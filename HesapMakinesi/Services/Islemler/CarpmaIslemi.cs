using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services.Islemler;

public class CarpmaIslemi : IIslem
{
    public int Kod => 3;
    public string Ad => "Çarpma";
    public string SonucBasligi => "Çarpım";

    public decimal Hesapla(decimal sayi1, decimal sayi2) => sayi1 * sayi2;
}
