using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Toplama(1) Çıkarma(2) Çarpma(3) Bölme(4) Mod(5) Çıkış(0): ");

            if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > 5)
            {
                Console.WriteLine("Lütfen sadece 0 ile 5 arasında bir sayı girin.\n");
                continue;
            }

            if (secim == 0)
                break;

            decimal sayi1 = SayiOku("Birinci sayıyı girin: ");
            decimal sayi2 = SayiOku("İkinci sayıyı girin: ");

            switch (secim)
            {
                case 1:
                    Console.WriteLine($"Toplam: {Formatla(sayi1 + sayi2)}\n");
                    break;
                case 2:
                    Console.WriteLine($"Fark: {Formatla(sayi1 - sayi2)}\n");
                    break;
                case 3:
                    Console.WriteLine($"Çarpım: {Formatla(sayi1 * sayi2)}\n");
                    break;
                case 4:
                    if (sayi2 == 0)
                        Console.WriteLine("Bir sayı sıfıra bölünemez.\n");
                    else
                        Console.WriteLine($"Bölüm: {Formatla(sayi1 / sayi2)}\n");
                    break;
                case 5:
                    if (sayi2 == 0)
                        Console.WriteLine("Bir sayı sıfıra bölünemez.\n");
                    else
                        Console.WriteLine($"Mod: {Formatla(sayi1 % sayi2)}\n");
                    break;
            }
        }
    }

    static decimal SayiOku(string mesaj)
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

    static string  Formatla(decimal sayi)
    {
        return sayi.ToString("0.############################");
    }
}







/* 	static void Main()
	{
		while (true)
		{
			Console.Write("Toplama için 1, Çıkarma için 2, Çarpma için 3, Bölme için 4, Mod için 5, Çıkış için 0: ");

            if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > 5)
            {
            Console.WriteLine("Lütfen sadece 0 ile 5 arasında bir sayı girin.");
            continue;
            }

            if (secim == 0)
            break;
                if(secim == 1)
            {
                Console.Write("Birinci sayıyı girin: ");
                BigInteger sayi1 = BigInteger.Parse(Console.ReadLine());
                Console.Write("İkinci sayıyı girin: ");
                BigInteger sayi2 = BigInteger.Parse(Console.ReadLine());
                Console.WriteLine($"Toplam: {sayi1 + sayi2}");
            }
            if(secim == 2)
            {
                Console.Write("Birinci sayıyı girin: ");
                BigInteger sayi1 = BigInteger.Parse(Console.ReadLine());
                Console.Write("İkinci sayıyı girin: ");
                BigInteger sayi2 = BigInteger.Parse(Console.ReadLine());
                Console.WriteLine($"Fark: {sayi1 - sayi2}");
            }
            if(secim == 3)
            {
                Console.Write("Birinci sayıyı girin: ");
                BigInteger sayi1 = BigInteger.Parse(Console.ReadLine());
                Console.Write("İkinci sayıyı girin: ");
                BigInteger sayi2 = BigInteger.Parse(Console.ReadLine());
                Console.WriteLine($"Çarpım: {sayi1 * sayi2}");
            }
            if(secim == 4)
            {
                Console.Write("Birinci sayıyı girin: ");
                double sayi1 = double.Parse(Console.ReadLine());
                Console.Write("İkinci sayıyı girin: ");
                double sayi2 = double.Parse(Console.ReadLine());
                if(sayi2 == 0)
                {
                    Console.WriteLine("Bir sayı sıfıra bölünemez.");
                    continue;
                }
                Console.WriteLine($"Bölüm: {sayi1 / sayi2}");
            }
            if(secim == 5)
            {
                Console.Write("Birinci sayıyı girin: ");
                BigInteger sayi1 = BigInteger.Parse(Console.ReadLine());
                Console.Write("İkinci sayıyı girin: ");
                BigInteger sayi2 = BigInteger.Parse(Console.ReadLine());
                if(sayi2 == 0)
                {
                    Console.WriteLine("Bir sayı sıfıra bölünemez.");
                    continue;
                }
                Console.WriteLine($"Mod: {sayi1 % sayi2}");
            }


		}
	}
}
*/