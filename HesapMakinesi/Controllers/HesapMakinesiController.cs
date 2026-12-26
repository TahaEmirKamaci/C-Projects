using HesapMakinesi.Interfaces;

namespace HesapMakinesi.Controllers;

/// <summary>
/// Hesap makinesi menü akışını ve işlem yürütmesini koordine eder.
/// </summary>
public class HesapMakinesiController
{
    private readonly IGirdiServisi _girdi;
    private readonly Dictionary<int, IIslem> _islemler;

    public HesapMakinesiController(IGirdiServisi girdi, IEnumerable<IIslem> islemler)
    {
        _girdi = girdi;
        _islemler = islemler.ToDictionary(i => i.Kod);
    }

    public void Calistir()
    {
        string menu = string.Join(" ", _islemler.Values.OrderBy(i => i.Kod).Select(i => $"{i.Ad}({i.Kod})")) + " Çıkış(0): ";
        int maxKod = _islemler.Keys.Max();

        while (true)
        {
            int secim = _girdi.SecimOku(menu, 0, maxKod);
            if (secim == 0)
                break;

            if (!_islemler.TryGetValue(secim, out IIslem? islem))
            {
                Console.WriteLine("Geçersiz işlem seçimi.\n");
                continue;
            }

            decimal sayi1 = _girdi.SayiOku("Birinci sayıyı girin: ");
            decimal sayi2 = _girdi.SayiOku("İkinci sayıyı girin: ");

            try
            {
                decimal sonuc = islem.Hesapla(sayi1, sayi2);
                Console.WriteLine($"{islem.SonucBasligi}: {Formatla(sonuc)}\n");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"{ex.Message}\n");
            }
        }
    }

    private static string Formatla(decimal sayi) =>
        sayi.ToString("0.############################");
}
