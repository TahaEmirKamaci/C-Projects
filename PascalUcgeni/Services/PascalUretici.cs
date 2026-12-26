using System.Numerics;
using PascalUcgeni.Interfaces;

namespace PascalUcgeni.Services;

public class PascalUretici : IPascalUretici
{
    public IReadOnlyList<IReadOnlyList<BigInteger>> SatirlariUret(int satirSayisi)
    {
        if (satirSayisi < 1)
            throw new ArgumentOutOfRangeException(nameof(satirSayisi), "Satır sayısı en az 1 olmalıdır.");

        var satirlar = new List<IReadOnlyList<BigInteger>>(satirSayisi);

        for (int satir = 0; satir < satirSayisi; satir++)
        {
            var mevcutSatir = new List<BigInteger>(satir + 1);
            BigInteger deger = BigInteger.One;

            for (int sutun = 0; sutun <= satir; sutun++)
            {
                mevcutSatir.Add(deger);
                deger = deger * (satir - sutun) / (sutun + 1);
            }

            satirlar.Add(mevcutSatir);
        }

        return satirlar;
    }
}
