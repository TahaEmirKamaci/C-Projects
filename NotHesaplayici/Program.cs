using NotHesaplayici.Controllers;
using NotHesaplayici.Interfaces;
using NotHesaplayici.Services;

IGirdiServisi girdiServisi = new KonsolGirdiServisi();
IHarfNotuBelirleyici harfBelirleyici = new StandartHarfNotuBelirleyici();
INotHesaplamaServisi hesaplamaServisi = new NotHesaplamaServisi(harfBelirleyici);

var controller = new NotHesaplayiciController(girdiServisi, hesaplamaServisi);
controller.Calistir();
