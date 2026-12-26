using System;

namespace nothesaplayici
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Çıkış (E) / Hesapla (H): ");
                string secim = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (secim == "E") break;
                if (secim != "H")
                {
                    Console.WriteLine("Sadece E veya H girin.");
                    continue;
                }

                Console.Write("Dersin adı: ");
                string dersAdi = Console.ReadLine() ?? "";

                int notSayisi = (int)SayiAl("Not adedi: ", 1, 100);
                double notHesapla = 0;
                int kalanYuzde = 100;

                for (int i = 0; i < notSayisi; i++)
                {
                    double not = SayiAl($"{i + 1}. not: ", 0, 100);

                    int minYuzde = (i == notSayisi - 1) ? kalanYuzde : 0;
                    int notYuzde = (int)SayiAl($"{i + 1}. yüzde (Kalan: {kalanYuzde}): ", minYuzde, kalanYuzde);

                    kalanYuzde -= notYuzde;
                    notHesapla += not * notYuzde / 100.0;
                }

                string harfNotu = HarfNotuBul(notHesapla);
                string durum = harfNotu == "FF" ? "KALDI" : "GEÇTİ";

                Console.WriteLine($"{dersAdi} | Ortalama: {notHesapla:0.##} | Harf: {harfNotu} | {durum}\n");
            }
        }

        static double SayiAl(string mesaj, double min, double max)
        {
            while (true)
            {
                Console.Write(mesaj);
                if (double.TryParse(Console.ReadLine(), out double deger) && deger >= min && deger <= max)
                    return deger;

                Console.WriteLine($"{min} ile {max} arasında bir sayı girin.");
            }
        }

        static string HarfNotuBul(double ort) => ort switch
        {
            >= 90 => "AA",
            >= 75 => "BA",
            >= 60 => "BB",
            >= 50 => "CB",
            >= 40 => "CC",
            >= 30 => "DC",
            >= 20 => "DD",
            _ => "FF"
        };
    }
}



// using System;

// namespace deneme
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             while (true)
//             {
//                 Console.Write("Çıkış (E) / Hesapla (H): ");
//                 string secim = (Console.ReadLine() ?? "").Trim().ToUpper();

//                 if (secim != "E" && secim != "H")
//                 {
//                     Console.WriteLine("Sadece E veya H girin.");
//                     continue;
//                 }

//                 if (secim == "E") break;

//                 Console.Write("Dersin adı: ");
//                 string dersAdi = Console.ReadLine() ?? "";

//                 int notSayisi;
//                 while (true)
//                 {
//                     Console.Write("Not adedi: ");
//                     if (int.TryParse(Console.ReadLine(), out notSayisi) && notSayisi > 0) break;
//                     Console.WriteLine("Geçerli bir sayı girin.");
//                 }

//                 double notHesapla = 0;
//                 int kalanYuzde = 100;

//                 for (int i = 0; i < notSayisi; i++)
//                 {
//                     double not;
//                     while (true)
//                     {
//                         Console.Write($"{i + 1}. not: ");
//                         if (double.TryParse(Console.ReadLine(), out not) && not >= 0 && not <= 100) break;
//                         Console.WriteLine("0-100 arası bir sayı girin.");
//                     }

//                     int notYuzde;
//                     while (true)
//                     {
//                         Console.Write($"{i + 1}. yüzde (Kalan: {kalanYuzde}): ");
//                         if (!int.TryParse(Console.ReadLine(), out notYuzde) || notYuzde < 0 || notYuzde > kalanYuzde)
//                         {
//                             Console.WriteLine($"0-{kalanYuzde} arası bir sayı girin.");
//                             continue;
//                         }
//                         if (i == notSayisi - 1 && notYuzde != kalanYuzde)
//                         {
//                             Console.WriteLine($"Son yüzde {kalanYuzde} olmalıdır.");
//                             continue;
//                         }
//                         kalanYuzde -= notYuzde;
//                         break;
//                     }

//                     notHesapla += not * notYuzde / 100.0;
//                 }

//                 string harfNotu = notHesapla >= 90 ? "AA"
//                                 : notHesapla >= 75 ? "BA"
//                                 : notHesapla >= 60 ? "BB"
//                                 : notHesapla >= 50 ? "CB"
//                                 : notHesapla >= 40 ? "CC"
//                                 : notHesapla >= 30 ? "DC"
//                                 : notHesapla >= 20 ? "DD"
//                                 : "FF";

//                 string durum = harfNotu == "FF" ? "KALDI" : "GEÇTİ";

//                 Console.WriteLine($"{dersAdi} | Ortalama: {notHesapla:0.##} | Harf: {harfNotu} | {durum}\n");
//             }
//         }
//     }
// }