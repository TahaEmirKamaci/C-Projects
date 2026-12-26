using HafizaKartiOyunu.Interfaces;
using HafizaKartiOyunu.Models;

namespace HafizaKartiOyunu.Services;

public class KonsolTahtaGoruntuleyici : ITahtaGoruntuleyici
{
    private const int Boyut = 4;

    public void TahtayiYazdir(IReadOnlyList<Kart> kartlar, string? baslik = null)
    {
        if (!string.IsNullOrWhiteSpace(baslik))
            Console.WriteLine(baslik);

        for (int satir = 0; satir < Boyut; satir++)
        {
            Console.Write("|");
            for (int sutun = 0; sutun < Boyut; sutun++)
            {
                Kart kart = kartlar[satir * Boyut + sutun];
                string icerik = kart.GorunurMu ? kart.Sembol.ToString() : kart.Numara.ToString();
                Console.Write($" {icerik} |");
            }
            Console.WriteLine();
        }

        Console.WriteLine("--------------------------");
    }

    public void OyunSonuYazdir(int toplamAdim, TimeSpan gecenSure)
    {
        Console.WriteLine("OYUN BİTTİ!");
        Console.WriteLine($"TOPLAM ADIM SAYISI = {toplamAdim}");
        Console.WriteLine($"TOPLAM SÜRE = {gecenSure.TotalMinutes:F2} dk");
    }
}
