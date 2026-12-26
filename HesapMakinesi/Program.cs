using HesapMakinesi.Controllers;
using HesapMakinesi.Interfaces;
using HesapMakinesi.Services;
using HesapMakinesi.Services.Islemler;

IGirdiServisi girdiServisi = new KonsolGirdiServisi();
IIslem[] islemler =
[
    new ToplamaIslemi(),
    new CikarmaIslemi(),
    new CarpmaIslemi(),
    new BolmeIslemi(),
    new ModIslemi()
];

var controller = new HesapMakinesiController(girdiServisi, islemler);
controller.Calistir();
