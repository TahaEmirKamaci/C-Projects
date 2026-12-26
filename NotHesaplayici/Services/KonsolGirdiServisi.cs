using NotHesaplayici.Interfaces;

namespace NotHesaplayici.Services;

public class KonsolGirdiServisi : IGirdiServisi
{
    public string SecimAl(string mesaj, params string[] gecerliSecimler)
    {
        while (true)
        {
            Console.Write(mesaj);
            string secim = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (gecerliSecimler.Contains(secim))
                return secim;

            Console.WriteLine($"Sadece {string.Join(" veya ", gecerliSecimler)} girin.");
        }
    }

    public string MetinAl(string mesaj)
    {
        Console.Write(mesaj);
        return Console.ReadLine() ?? "";
    }

    public double SayiAl(string mesaj, double min, double max)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (double.TryParse(Console.ReadLine(), out double deger) && deger >= min && deger <= max)
                return deger;

            Console.WriteLine($"{min} ile {max} arasında bir sayı girin.");
        }
    }
}
