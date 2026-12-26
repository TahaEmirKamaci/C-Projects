using System.Numerics;
using PascalUcgeni.Interfaces;

namespace PascalUcgeni.Services;

public class KonsolPascalGoruntuleyici : IPascalGoruntuleyici
{
    public void Yazdir(IReadOnlyList<IReadOnlyList<BigInteger>> satirlar)
    {
        int toplamSatir = satirlar.Count;

        for (int i = 0; i < toplamSatir; i++)
        {
            Console.Write(new string(' ', (toplamSatir - i - 1) * 2));
            foreach (BigInteger deger in satirlar[i])
            {
                Console.Write(deger + "   ");
            }
            Console.WriteLine();
        }
    }
}
