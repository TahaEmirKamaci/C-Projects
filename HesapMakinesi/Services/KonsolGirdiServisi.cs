using System.Globalization;
using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Services;

public class KonsolGirdiServisi : IGirdiServisi
{
    public int SecimOku(string mesaj, int min, int max)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (int.TryParse(Console.ReadLine(), out int secim) && secim >= min && secim <= max)
                return secim;

            Console.WriteLine($"Lütfen sadece {min} ile {max} arasında bir sayı girin.\n");
        }
    }

    public decimal SayiOku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? girdi = Console.ReadLine()?.Trim().Replace(',', '.');

            if (decimal.TryParse(
                girdi,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal sayi))
            {
                return sayi;
            }

            Console.WriteLine("Hatalı giriş! Lütfen geçerli bir sayı girin (ör. 12, 3.5 veya 3,5).");
        }
    }
}
