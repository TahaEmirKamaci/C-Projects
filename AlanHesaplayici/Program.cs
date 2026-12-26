using AlanHesaplayici.Controllers;
using AlanHesaplayici.Interfaces;
using AlanHesaplayici.Services;

IGirdiServisi girdiServisi = new KonsolGirdiServisi();
var controller = new AlanHesaplayiciController(girdiServisi);
controller.Calistir();
