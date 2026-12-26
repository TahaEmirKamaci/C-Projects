using PascalUcgeni.Interfaces;

namespace PascalUcgeni.Services;

public class KonsolGirdiServisi : IGirdiServisi
{
    public string KomutOku(string mesaj)
    {
        Console.Write(mesaj);
        return (Console.ReadLine() ?? "").Trim();
    }

    public int? SatirSayisiOku(string mesaj)
    {
        Console.Write(mesaj);
        if (int.TryParse(Console.ReadLine(), out int satirSayisi) && satirSayisi >= 1)
            return satirSayisi;

        Console.WriteLine("Lütfen 1 veya daha büyük bir sayı girin.");
        return null;
    }
}
