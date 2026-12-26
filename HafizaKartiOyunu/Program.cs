using HafizaKartiOyunu.Controllers;
using HafizaKartiOyunu.Interfaces;
using HafizaKartiOyunu.Services;

IKartDagitici dagitici = new RastgeleKartDagitici();
ITahtaGoruntuleyici goruntuleyici = new KonsolTahtaGoruntuleyici();
IGirdiServisi girdiServisi = new KonsolGirdiServisi();

var controller = new HafizaOyunuController(dagitici, goruntuleyici, girdiServisi);
controller.Baslat();
