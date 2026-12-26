using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class Daire : ISekil
{
    private readonly double _yaricap;

    public Daire(double yaricap)
    {
        if (yaricap <= 0)
            throw new ArgumentException("Yarıçap 0'dan büyük olmalıdır.");
        _yaricap = yaricap;
    }

    public string Ad => "Daire";

    public double AlanHesapla() => Math.PI * _yaricap * _yaricap;

    public double CevreHesapla() => 2 * Math.PI * _yaricap;
}
