using HafizaKartiOyunu.Interfaces;

namespace HafizaKartiOyunu.Services;

public class KonsolGirdiServisi : IGirdiServisi
{
    public int KartNumarasiOku(string ilkMesaj, int min, int max)
    {
        Console.Write(ilkMesaj);

        while (true)
        {
            string? girdi = Console.ReadLine()?.Trim();
            if (int.TryParse(girdi, out int numara) && numara >= min && numara <= max)
                return numara;

            Console.Write("Lütfen geçerli bir kart seçiniz >> ");
        }
    }
}
