using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class Kare : ISekil
{
    private readonly double _kenar;

    public Kare(double kenar)
    {
        if (kenar <= 0)
            throw new ArgumentException("Kenar uzunluğu 0'dan büyük olmalıdır.");
        _kenar = kenar;
    }

    public string Ad => "Kare";

    public double AlanHesapla() => _kenar * _kenar;

    public double CevreHesapla() => 4 * _kenar;
}
