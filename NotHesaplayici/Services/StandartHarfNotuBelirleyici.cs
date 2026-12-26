using NotHesaplayici.Interfaces;

namespace NotHesaplayici.Services;

public class StandartHarfNotuBelirleyici : IHarfNotuBelirleyici
{
    public string HarfNotuBul(double ortalama) => ortalama switch
    {
        >= 90 => "AA",
        >= 75 => "BA",
        >= 60 => "BB",
        >= 50 => "CB",
        >= 40 => "CC",
        >= 30 => "DC",
        >= 20 => "DD",
        _ => "FF"
    };
}
