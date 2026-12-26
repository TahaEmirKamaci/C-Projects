using NotHesaplayici.Interfaces;
using NotHesaplayici.Models;

namespace NotHesaplayici.Controllers;

/// <summary>
/// Ders notu girişi ve sonuç gösterimi akışını yönetir.
/// </summary>
public class NotHesaplayiciController
{
    private readonly IGirdiServisi _girdi;
    private readonly INotHesaplamaServisi _hesaplamaServisi;

    public NotHesaplayiciController(IGirdiServisi girdi, INotHesaplamaServisi hesaplamaServisi)
    {
        _girdi = girdi;
        _hesaplamaServisi = hesaplamaServisi;
    }

    public void Calistir()
    {
        while (true)
        {
            string secim = _girdi.SecimAl("Çıkış (E) / Hesapla (H): ", "E", "H");
            if (secim == "E")
                break;

            string dersAdi = _girdi.MetinAl("Dersin adı: ");
            int notSayisi = (int)_girdi.SayiAl("Not adedi: ", 1, 100);

            var notlar = NotKalemleriniTopla(notSayisi);
            DersSonucu sonuc = _hesaplamaServisi.Hesapla(dersAdi, notlar);

            Console.WriteLine($"{sonuc.DersAdi} | Ortalama: {sonuc.Ortalama:0.##} | Harf: {sonuc.HarfNotu} | {sonuc.DurumMetni}\n");
        }
    }

    private List<NotKalemi> NotKalemleriniTopla(int notSayisi)
    {
        var notlar = new List<NotKalemi>(notSayisi);
        int kalanYuzde = 100;

        for (int i = 0; i < notSayisi; i++)
        {
            double puan = _girdi.SayiAl($"{i + 1}. not: ", 0, 100);
            int minYuzde = (i == notSayisi - 1) ? kalanYuzde : 0;
            int yuzde = (int)_girdi.SayiAl($"{i + 1}. yüzde (Kalan: {kalanYuzde}): ", minYuzde, kalanYuzde);

            kalanYuzde -= yuzde;
            notlar.Add(new NotKalemi(puan, yuzde));
        }

        return notlar;
    }
}
