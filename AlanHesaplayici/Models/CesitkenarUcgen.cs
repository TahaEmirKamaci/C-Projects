using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class CesitkenarUcgen : ISekil
{
    private readonly double _a;
    private readonly double _b;
    private readonly double _c;

    public CesitkenarUcgen(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
            throw new ArgumentException("Kenar uzunlukları 0'dan büyük olmalıdır.");
        if (a + b <= c || a + c <= b || b + c <= a)
            throw new ArgumentException("Geçersiz üçgen: iki kenarın toplamı üçüncüden büyük olmalı.");

        _a = a;
        _b = b;
        _c = c;
    }

    public string Ad => "Çeşitkenar üçgen";

    public double AlanHesapla()
    {
        double s = (_a + _b + _c) / 2;
        return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));
    }

    public double CevreHesapla() => _a + _b + _c;
}
