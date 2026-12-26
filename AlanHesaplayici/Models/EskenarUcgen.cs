using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class EskenarUcgen : ISekil
{
    private readonly double _kenar;

    public EskenarUcgen(double kenar)
    {
        if (kenar <= 0)
            throw new ArgumentException("Kenar uzunluğu 0'dan büyük olmalıdır.");
        _kenar = kenar;
    }

    public string Ad => "Eşkenar üçgen";

    public double AlanHesapla() => Math.Sqrt(3) / 4 * _kenar * _kenar;

    public double CevreHesapla() => 3 * _kenar;
}
