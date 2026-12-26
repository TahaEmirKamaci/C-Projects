using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services.Islemler;

public class BolmeIslemi : IIslem
{
    public int Kod => 4;
    public string Ad => "Bölme";
    public string SonucBasligi => "Bölüm";

    public decimal Hesapla(decimal sayi1, decimal sayi2)
    {
        if (sayi2 == 0)
            throw new DivideByZeroException("Bir sayı sıfıra bölünemez.");

        return sayi1 / sayi2;
    }
}
