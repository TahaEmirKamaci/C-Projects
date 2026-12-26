using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services.Islemler;

public class ToplamaIslemi : IIslem
{
    public int Kod => 1;
    public string Ad => "Toplama";
    public string SonucBasligi => "Toplam";

    public decimal Hesapla(decimal sayi1, decimal sayi2) => sayi1 + sayi2;
}
