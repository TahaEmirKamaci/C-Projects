using AlanHesaplayici.Interfaces;
using AlanHesaplayici.Models;

namespace AlanHesaplayici.Controllers;

/// <summary>
/// Şekil seçimi, kullanıcı girdisi ve alan/çevre hesaplama akışını yönetir.
/// </summary>
public class AlanHesaplayiciController
{
    private readonly IGirdiServisi _girdi;

    public AlanHesaplayiciController(IGirdiServisi girdi)
    {
        _girdi = girdi;
    }

    public void Calistir()
    {
        while (true)
        {
            int secim = _girdi.OkuSecim("Çıkış (0) / Hesapla (1): ", 0, 1);
            if (secim == 0)
                break;

            int islem = _girdi.OkuSecim("Alan için 1, Çevre için 2: ", 1, 2);

            try
            {
                ISekil sekil = SekilOlustur();
                double sonuc = islem == 1 ? sekil.AlanHesapla() : sekil.CevreHesapla();
                string islemAdi = islem == 1 ? "alanı" : "çevresi";

                Console.WriteLine($"{sekil.Ad} {islemAdi}: {sonuc:F2}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
        }
    }

    private ISekil SekilOlustur()
    {
        int anaSecim = _girdi.OkuSecim("Üçgen için 1, Kare için 2, Dikdörtgen için 3, Daire için 4: ", 1, 4);

        return anaSecim switch
        {
            1 => UcgenOlustur(),
            2 => new Kare(_girdi.OkuPozitifSayi("Kenar uzunluğu: ")),
            3 => new Dikdortgen(_girdi.OkuPozitifSayi("Uzunluk: "), _girdi.OkuPozitifSayi("Genişlik: ")),
            4 => new Daire(_girdi.OkuPozitifSayi("Yarıçap: ")),
            _ => throw new InvalidOperationException("Geçersiz şekil seçimi.")
        };
    }

    private ISekil UcgenOlustur()
    {
        int ucgenSecim = _girdi.OkuSecim("Eşkenar için 1, İkizkenar için 2, Çeşitkenar için 3: ", 1, 3);

        return ucgenSecim switch
        {
            1 => new EskenarUcgen(_girdi.OkuPozitifSayi("Kenar uzunluğu: ")),
            2 => new IkizkenarUcgen(
                _girdi.OkuPozitifSayi("Taban uzunluğu: "),
                _girdi.OkuPozitifSayi("Eş kenarların uzunluğu: ")),
            3 => new CesitkenarUcgen(
                _girdi.OkuPozitifSayi("1. kenar: "),
                _girdi.OkuPozitifSayi("2. kenar: "),
                _girdi.OkuPozitifSayi("3. kenar: ")),
            _ => throw new InvalidOperationException("Geçersiz üçgen seçimi.")
        };
    }
}
