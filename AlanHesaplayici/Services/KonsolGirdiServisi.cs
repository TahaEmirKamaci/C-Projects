using System.Globalization;
using AlanHesaplayici.Interfaces;

namespace AlanHesaplayici.Services;

public class KonsolGirdiServisi : IGirdiServisi
{
    public int OkuSecim(string mesaj, int min, int max)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int deger) && deger >= min && deger <= max)
                return deger;

            Console.WriteLine($"Lütfen {min} ile {max} arasında bir sayı girin.");
        }
    }

    public double OkuPozitifSayi(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string giris = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out double deger) && deger > 0)
                return deger;

            Console.WriteLine("Lütfen 0'dan büyük geçerli bir sayı girin.");
        }
    }
}
