using System;
using System.Globalization;

namespace deneme
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                int secim = OkuSecim("Çıkış (0) / Hesapla (1): ", 0, 1);
                if (secim == 0) break;

                int islem = OkuSecim("Alan için 1, Çevre için 2: ", 1, 2);

                int sekil = OkuSecim("Üçgen için 1, Kare için 2, Dikdörtgen için 3, Daire için 4: ", 1, 4);

                if (sekil == 1)
                {
                    sekil = OkuSecim("Eşkenar için 1, İkizkenar için 2, Çeşitkenar için 3: ", 1, 3);
                }
                else
                {
                    sekil += 2; 
                }

                if (islem == 1)
                    AlanHesapla(sekil);
                else
                    CevreHesapla(sekil);

                Console.WriteLine();
            }
        }

        static void AlanHesapla(int sekil)
        {
            switch (sekil)
            {
                case 1:
                    double ek = OkuDouble("Kenar uzunluğu: ");
                    Sonuc("Eşkenar üçgenin alanı", Math.Sqrt(3) / 4 * ek * ek);
                    break;

                case 2: 
                    double taban = OkuDouble("Taban uzunluğu: ");
                    double ikiz = OkuDouble("Eş kenarların uzunluğu: ");
                    if (ikiz <= taban / 2)
                    {
                        Console.WriteLine("Geçersiz üçgen: eş kenarlar tabanın yarısından büyük olmalı.");
                        return;
                    }
                    double yukseklik = Math.Sqrt(ikiz * ikiz - taban * taban / 4);
                    Sonuc("İkizkenar üçgenin alanı", taban * yukseklik / 2);
                    break;

                case 3: 
                    var (a, b, c) = UcKenarOku();
                    if (!UcgenGecerliMi(a, b, c)) return;
                    double s = (a + b + c) / 2;
                    Sonuc("Çeşitkenar üçgenin alanı", Math.Sqrt(s * (s - a) * (s - b) * (s - c)));
                    break;

                case 4: 
                    double k = OkuDouble("Kenar uzunluğu: ");
                    Sonuc("Karenin alanı", k * k);
                    break;

                case 5: 
                    Sonuc("Dikdörtgenin alanı",
                        OkuDouble("Uzunluk: ") * OkuDouble("Genişlik: "));
                    break;

                case 6: 
                    double r = OkuDouble("Yarıçap: ");
                    Sonuc("Dairenin alanı", Math.PI * r * r);
                    break;
            }
        }

        static void CevreHesapla(int sekil)
        {
            switch (sekil)
            {
                case 1: 
                    Sonuc("Eşkenar üçgenin çevresi", 3 * OkuDouble("Kenar uzunluğu: "));
                    break;

                case 2: 
                    double taban = OkuDouble("Taban uzunluğu: ");
                    double ikiz = OkuDouble("Eş kenarların uzunluğu: ");
                    Sonuc("İkizkenar üçgenin çevresi", taban + 2 * ikiz);
                    break;

                case 3: 
                    var (a, b, c) = UcKenarOku();
                    if (!UcgenGecerliMi(a, b, c)) return;
                    Sonuc("Çeşitkenar üçgenin çevresi", a + b + c);
                    break;

                case 4:
                    Sonuc("Karenin çevresi", 4 * OkuDouble("Kenar uzunluğu: "));
                    break;

                case 5: 
                    Sonuc("Dikdörtgenin çevresi",
                        2 * (OkuDouble("Uzunluk: ") + OkuDouble("Genişlik: ")));
                    break;

                case 6: 
                    Sonuc("Dairenin çevresi", 2 * Math.PI * OkuDouble("Yarıçap: "));
                    break;
            }
        }

        
        static (double, double, double) UcKenarOku() =>
            (OkuDouble("1. kenar: "), OkuDouble("2. kenar: "), OkuDouble("3. kenar: "));

        static bool UcgenGecerliMi(double a, double b, double c)
        {
            if (a + b > c && a + c > b && b + c > a) return true;
            Console.WriteLine("Geçersiz üçgen: iki kenarın toplamı üçüncüden büyük olmalı.");
            return false;
        }

        static void Sonuc(string baslik, double deger) =>
            Console.WriteLine($"{baslik}: {deger:F2}");

        static int OkuSecim(string mesaj, int min, int max)
        {
            while (true)
            {
                Console.Write(mesaj);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int deger) && deger >= min && deger <= max)
                    return deger;
                Console.WriteLine($"Lütfen {min} ile {max} arasında bir sayı girin.");
            }
        }

        static double OkuDouble(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string giris = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out double deger) && deger > 0)
                    return deger;
                Console.WriteLine("Lütfen 0'dan büyük geçerli bir sayı girin.");
            }
        }
        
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
//                 Console.Write("Çıkış (0) / Hesapla (1): ");
//                 int secim = int.Parse((Console.ReadLine() ?? "").Trim());

//                 if (secim == 0) break;
//                 if (secim != 1)
//                 {
//                     Console.WriteLine("Sadece 0 veya 1 girin.");
//                     continue;
//                 }

//                 if (secim == 1)
//                 {
//                     Console.Write(" Alan için 1'i seçin Çevre için 2 seçin: ");
//                     int secim = int.Parse((Console.ReadLine() ?? "").Trim());
//                     if (secim == 1)
//                     {
//                         Console.Write("Üçgen için 1 Kare için 2 Dikdörtgen için 3 Daire için 4 ");
//                         int secim = int.Parse((Console.ReadLine() ?? "").Trim());
//                         if(secim == 1)
//                         {
//                          Console.Write(" Eşkenar üçgen için 1 İkizkenar üçgen için 2 Çeşitkenar üçgen için 3");
//                          int secim = int.Parse((Console.ReadLine() ?? "").Trim());
//                           if(secim == 1)
//                             {
//                                 Console.Write(" Eşkenar üçgenin kenar uzunluğunu girin: ");
//                                 double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (kenar <= 0)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenar uzunluğu 0'dan büyük olmalı.");
//                                     continue;
//                                 }
//                                 double alan = (Math.Sqrt(3) / 4) * kenar * kenar;
//                                 Console.WriteLine($"Eşkenar üçgenin alanı: {alan}");
//                             }
//                             if(secim == 2)
//                             {
//                                 Console.Write("İkizkenar üçgenin taban uzunluğunu girin: ");
//                                 double taban = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 Console.Write("İkizkenar üçgenin kenar uzunluğunu girin: ");
//                                 double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (taban <= 0 || kenar <= 0 || 2 * kenar <= taban)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenarlar 0'dan büyük olmalı ve eş kenarların toplamı tabandan büyük olmalı.");
//                                     continue;
//                                 }
//                                 double yukseklik = Math.Sqrt(kenar * kenar - (taban /2) * (taban /2));
//                                 double alan = (taban * yukseklik) / 2;
//                                 Console.WriteLine($"İkizkenar üçgenin alanı: {alan}");
//                             }
//                             if(secim == 3)
//                             {
//                                 Console.Write("çetişkenar üçgenin kenar uzunluklarını girin:");
//                                 duble a = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 duble b = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 duble c = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenarlar 0'dan büyük olmalı ve iki kenarın toplamı üçüncüden büyük olmalı.");
//                                     continue;
//                                 }
//                                 double s = (a + b + c) / 2;
//                                 double alan = Math.Sqrt(s * (s - a) * (s - b) * (s - c));
//                                 Console.WriteLine($"Çeşitkenar üçgenin alanı: {alan}");
//                                 }
//                         }    
//                         if(secim == 2)
//                         {
//                             Console.Write("Karenin kenar uzunluğunu girin: ");
//                             double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double alan = kenar * kenar;
//                             Console.WriteLine($"Karenin alanı: {alan}");
//                         }
//                         if(secim == 3)
//                         {
//                             Console.Write("Dikdörtgenin uzunluğunu girin: ");
//                             double uzunluk = double.Parse((Console.ReadLine() ?? "").Trim());
//                             Console.Write("Dikdörtgenin genişliğini girin: ");
//                             double genislik = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double alan = uzunluk * genislik;
//                             Console.WriteLine($"Dikdörtgenin alanı: {alan}");
//                         }
//                         if(secim == 4)
//                         {
//                             Console.Write("Dairenin yarıçapını girin: ");
//                             double yaricap = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double alan = Math.PI * yaricap * yaricap;
//                             Console.WriteLine($"Dairenin alanı: {alan}");
//                         }
//                     }
//                     if (secim == 2)
//                     {
//                         Console.Write("Üçgen için 1 Kare için 2 Dikdörtgen için 3 Daire için 4 ");
//                         int secim = int.Parse((Console.ReadLine() ?? "").Trim());
//                         if(secim == 1)
//                         {
//                            Console.Write(" Eşkenar üçgen için 1 İkizkenar üçgen için 2 Çeşitkenar üçgen için 3");
//                          int secim = int.Parse((Console.ReadLine() ?? "").Trim());
//                           if(secim == 1)
//                             {
//                                Console.Write(" Eşkenar üçgenin kenar uzunluğunu girin: ");
//                                 double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (kenar <= 0)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenar uzunluğu 0'dan büyük olmalı.");
//                                     continue;
//                                 }
//                                 double cevre = 3 * kenar;
//                                 Console.WriteLine($"Eşkenar üçgenin çevresi: {cevre}");
//                             }
//                             if(secim == 2)
//                             {
//                                 Console.Write("İkizkenar üçgenin kenar uzunluğunu girin: ");
//                                 double taban = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 Console.Write("İkizkenar üçgenin diğer kenar uzunluğunu girin: ");
//                                 double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (taban <= 0 || kenar <= 0 || 2 * kenar <= taban)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenarlar 0'dan büyük olmalı ve eş kenarların toplamı tabandan büyük olmalı.");
//                                     continue;
//                                 }
//                                 double cevre = taban + 2 * kenar;
//                                 Console.WriteLine($"İkizkenar üçgenin çevresi: {cevre}");

//                             }
//                             if(secim == 3)
//                             {
//                                 Console.Write("Çeşitkenar üçgenin 3 kenar uzunluklarını girin: ");
//                                 double a = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 double b = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 double c = double.Parse((Console.ReadLine() ?? "").Trim());
//                                 if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
//                                 {
//                                     Console.WriteLine("Geçersiz üçgen: kenarlar 0'dan büyük olmalı ve iki kenarın toplamı üçüncüden büyük olmalı.");
//                                     continue;
//                                 }
//                                 double cevre = a + b + c;
//                                 Console.WriteLine($"Çeşitkenar üçgenin çevresi: {cevre}");
//                             }
//                         }
//                         if(secim == 2)
//                         {
//                             Console.Write("Karenin kenar uzunluğunu girin: ");
//                             double kenar = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double cevre = 4 * kenar;
//                             Console.WriteLine($"Karenin çevresi: {cevre}");
//                         }
//                         if(secim == 3)
//                         {
//                             Console.Write("Dikdörtgenin uzunluğunu girin: ");
//                             double uzunluk = double.Parse((Console.ReadLine() ?? "").Trim());
//                             Console.Write("Dikdörtgenin genişliğini girin: ");
//                             double genislik = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double cevre = 2 * (uzunluk + genislik);
//                             Console.WriteLine($"Dikdörtgenin çevresi: {cevre}");
//                         }
//                         if(secim == 4)
//                         {
//                             Console.Write("Dairenin yarıçapını girin: ");
//                             double yaricap = double.Parse((Console.ReadLine() ?? "").Trim());
//                             double cevre = 2 * Math.PI * yaricap;
//                             Console.WriteLine($"Dairenin çevresi: {cevre}");
//                         }
//                     }
//                     else
//                     {
//                         Console.WriteLine("Sadece 1 veya 2 girin.");
//                         continue;
//                     }

//                 }
                

//             }
//         }
//     }
// }