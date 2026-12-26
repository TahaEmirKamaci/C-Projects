using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services.Islemler;

public class CikarmaIslemi : IIslem
{
    public int Kod => 2;
    public string Ad => "Çıkarma";
    public string SonucBasligi => "Fark";

    public decimal Hesapla(decimal sayi1, decimal sayi2) => sayi1 - sayi2;
}
