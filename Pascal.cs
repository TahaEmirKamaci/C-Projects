using System;
using System.Numerics;

class Program
{
	static void Main()
	{
		while (true)
		{
			Console.Write("Pascal üçgenini görüntülemek için G, çıkmak için E tuşuna basın: ");
			string? secim = Console.ReadLine();

			if (string.Equals(secim, "e", StringComparison.OrdinalIgnoreCase))
				break;

			if (!string.Equals(secim, "g", StringComparison.OrdinalIgnoreCase))
			{
				Console.WriteLine("Lütfen G veya E tuşuna basın.");
				continue;
			}

			Console.Write("Satır sayısını girin: ");
			if (!int.TryParse(Console.ReadLine(), out int satirSayisi) || satirSayisi < 1)
			{
				Console.WriteLine("Lütfen 1 veya daha büyük bir sayı girin.");
				continue;
			}

			for (int satir = 0; satir < satirSayisi; satir++)
			{
				Console.Write(new string(' ', (satirSayisi - satir - 1) * 2));
				BigInteger deger = BigInteger.One;

				for (int sutun = 0; sutun <= satir; sutun++)
				{
					Console.Write(deger + "   ");
					deger = deger * (satir - sutun) / (sutun + 1);
				}

				Console.WriteLine();
			}
		}
	}
}
