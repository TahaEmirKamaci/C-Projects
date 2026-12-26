using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Models;

public class Dikdortgen : ISekil
{
    private readonly double _uzunluk;
    private readonly double _genislik;

    public Dikdortgen(double uzunluk, double genislik)
    {
        if (uzunluk <= 0 || genislik <= 0)
            throw new ArgumentException("Uzunluk ve genişlik 0'dan büyük olmalıdır.");
        _uzunluk = uzunluk;
        _genislik = genislik;
    }

    public string Ad => "Dikdörtgen";

    public double AlanHesapla() => _uzunluk * _genislik;

    public double CevreHesapla() => 2 * (_uzunluk + _genislik);
}
