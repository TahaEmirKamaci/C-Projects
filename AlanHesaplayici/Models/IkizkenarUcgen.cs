using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class IkizkenarUcgen : ISekil
{
    private readonly double _taban;
    private readonly double _ikizKenar;

    public IkizkenarUcgen(double taban, double ikizKenar)
    {
        if (taban <= 0 || ikizKenar <= 0)
            throw new ArgumentException("Kenar uzunlukları 0'dan büyük olmalıdır.");
        if (ikizKenar <= taban / 2)
            throw new ArgumentException("Geçersiz üçgen: eş kenarlar tabanın yarısından büyük olmalı.");

        _taban = taban;
        _ikizKenar = ikizKenar;
    }

    public string Ad => "İkizkenar üçgen";

    public double AlanHesapla()
    {
        double yukseklik = Math.Sqrt(_ikizKenar * _ikizKenar - _taban * _taban / 4);
        return _taban * yukseklik / 2;
    }

    public double CevreHesapla() => _taban + 2 * _ikizKenar;
}
