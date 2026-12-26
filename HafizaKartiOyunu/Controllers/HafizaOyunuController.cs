using System.Diagnostics;
using HafizaKartiOyunu.Interfaces;
using HafizaKartiOyunu.Models;

namespace HafizaKartiOyunu.Controllers;

/// <summary>
/// 4x4 hafıza kartı oyununun akışını, kart açma/eşleştirme kurallarını ve süreyi yönetir.
/// </summary>
public class HafizaOyunuController
{
    private readonly IKartDagitici _dagitici;
    private readonly ITahtaGoruntuleyici _goruntuleyici;
    private readonly IGirdiServisi _girdi;

    public HafizaOyunuController(
        IKartDagitici dagitici,
        ITahtaGoruntuleyici goruntuleyici,
        IGirdiServisi girdi)
    {
        _dagitici = dagitici;
        _goruntuleyici = goruntuleyici;
        _girdi = girdi;
    }

    public void Baslat()
    {
        IReadOnlyList<Kart> kartlar = _dagitici.KartlariOlustur();
        int adimSayisi = 0;
        var sureOlcer = Stopwatch.StartNew();

        while (kartlar.Any(k => !k.Eslesmis))
        {
            _goruntuleyici.TahtayiYazdir(kartlar);

            Kart birinciKart = KapaliKartSec(kartlar, "Lütfen 1. Kartı seçiniz >> ");
            birinciKart.GeciciAcik = true;
            adimSayisi++;

            Kart ikinciKart = KapaliKartSec(kartlar, "Lütfen 2. Kartı seçiniz >> ");
            ikinciKart.GeciciAcik = true;
            adimSayisi++;

            bool tumuAcilacak = kartlar.Count(k => !k.Eslesmis) == 2 && birinciKart.Sembol == ikinciKart.Sembol;
            if (tumuAcilacak)
                Console.WriteLine("<<End of the Game>>");

            _goruntuleyici.TahtayiYazdir(kartlar, "Seçiminiz:");

            if (birinciKart.Sembol == ikinciKart.Sembol)
            {
                birinciKart.Eslesmis = true;
                ikinciKart.Eslesmis = true;
            }

            birinciKart.GeciciAcik = false;
            ikinciKart.GeciciAcik = false;
        }

        sureOlcer.Stop();
        _goruntuleyici.OyunSonuYazdir(adimSayisi, sureOlcer.Elapsed);
    }

    private Kart KapaliKartSec(IReadOnlyList<Kart> kartlar, string mesaj)
    {
        while (true)
        {
            int numara = _girdi.KartNumarasiOku(mesaj, 1, kartlar.Count);
            Kart secilen = kartlar[numara - 1];

            if (!secilen.GorunurMu)
                return secilen;

            Console.WriteLine("Açık olan bir kart seçtiniz!");
        }
    }
}
