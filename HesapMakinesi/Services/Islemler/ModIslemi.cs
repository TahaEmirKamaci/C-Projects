using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services.Islemler;

public class ModIslemi : IIslem
{
    public int Kod => 5;
    public string Ad => "Mod";
    public string SonucBasligi => "Mod";

    public decimal Hesapla(decimal sayi1, decimal sayi2)
    {
        if (sayi2 == 0)
            throw new DivideByZeroException("Bir sayı sıfıra bölünemez.");

        return sayi1 % sayi2;
    }
}
