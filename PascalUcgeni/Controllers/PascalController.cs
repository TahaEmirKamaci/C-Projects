using System.Numerics;
using PascalUcgeni.Interfaces;

namespace PascalUcgeni.Controllers;

/// <summary>
/// Pascal üçgeni kullanıcı akışını, üretim ve görüntüleme servislerini koordine eder.
/// </summary>
public class PascalController
{
    private readonly IGirdiServisi _girdi;
    private readonly IPascalUretici _uretici;
    private readonly IPascalGoruntuleyici _goruntuleyici;

    public PascalController(
        IGirdiServisi girdi,
        IPascalUretici uretici,
        IPascalGoruntuleyici goruntuleyici)
    {
        _girdi = girdi;
        _uretici = uretici;
        _goruntuleyici = goruntuleyici;
    }

    public void Calistir()
    {
        while (true)
        {
            string secim = _girdi.KomutOku("Pascal üçgenini görüntülemek için G, çıkmak için E tuşuna basın: ");

            if (string.Equals(secim, "e", StringComparison.OrdinalIgnoreCase))
                break;

            if (!string.Equals(secim, "g", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Lütfen G veya E tuşuna basın.");
                continue;
            }

            int? satirSayisi = _girdi.SatirSayisiOku("Satır sayısını girin: ");
            if (satirSayisi is null)
                continue;

            IReadOnlyList<IReadOnlyList<BigInteger>> satirlar = _uretici.SatirlariUret(satirSayisi.Value);
            _goruntuleyici.Yazdir(satirlar);
        }
    }
}
