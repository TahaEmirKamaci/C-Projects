using PascalUcgeni.Controllers;
using PascalUcgeni.Interfaces;
using PascalUcgeni.Services;

IGirdiServisi girdiServisi = new KonsolGirdiServisi();
IPascalUretici uretici = new PascalUretici();
IPascalGoruntuleyici goruntuleyici = new KonsolPascalGoruntuleyici();

var controller = new PascalController(girdiServisi, uretici, goruntuleyici);
controller.Calistir();
