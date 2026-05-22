using Microsoft.AspNetCore.Mvc;
using ApartmanAidatYonetimi.Data;
using ApartmanAidatYonetimi.Models;
using System;
using System.Linq;

namespace ApartmanAidatYonetimi.Controllers
{
    [Route("AidatSistemi/Yonetim")] 
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("")]
        [Route("Index")]
        public IActionResult Index(string filtre = "Tumu")
        {
            var sakinler = _context.Kullanicilar.ToList();
            ViewBag.TumAidatlar = _context.Aidatlar.ToList();
            ViewBag.AktifFiltre = filtre;
            return View("Index", sakinler);
        }

        [HttpGet]
        [Route("SakinEkle")]
        public IActionResult SakinEkle()
        {
            return View("SakinEkle");
        }

        [HttpPost]
        [Route("SakinEkle")]
        public IActionResult SakinEkle(AppUser yeniSakin)
        {
           
            yeniSakin.Rol = "Kullanici";

         
            if (string.IsNullOrEmpty(yeniSakin.Telefon))
            {
                yeniSakin.Telefon = "Belirtilmedi";
            }

            ModelState.Remove("Rol");
            ModelState.Remove("Telefon");

            if (ModelState.IsValid)
            {
                _context.Kullanicilar.Add(yeniSakin);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Hata = "Lütfen kişinin sisteme girebilmesi için E-posta ve Şifre dahil tüm alanları doldurun.";
            return View("SakinEkle", yeniSakin);
        }

        [Route("SakinSil/{id}")]
        public IActionResult SakinSil(int id)
        {
            var silinecekKisi = _context.Kullanicilar.Find(id);
            if (silinecekKisi != null)
            {
                _context.Kullanicilar.Remove(silinecekKisi);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("SakinDuzenle/{id}")]
        public IActionResult SakinDuzenle(int id)
        {
            var duzenlenecekKisi = _context.Kullanicilar.Find(id);
            if (duzenlenecekKisi == null) return NotFound();
            return View("SakinDuzenle", duzenlenecekKisi);
        }

        [HttpPost]
        [Route("SakinDuzenle/{id}")]
        public IActionResult SakinDuzenle(AppUser guncelSakin)
        {
            ModelState.Remove("Email");
            ModelState.Remove("Sifre");

         
            if (string.IsNullOrEmpty(guncelSakin.Telefon))
            {
                guncelSakin.Telefon = "Belirtilmedi";
            }

            if (ModelState.IsValid)
            {
                var mevcutKisi = _context.Kullanicilar.Find(guncelSakin.Id);
                if (mevcutKisi != null)
                {
                    mevcutKisi.Ad = guncelSakin.Ad;
                    mevcutKisi.Soyad = guncelSakin.Soyad;
                    mevcutKisi.DaireNo = guncelSakin.DaireNo;
                    mevcutKisi.Telefon = guncelSakin.Telefon;
                    mevcutKisi.Rol = guncelSakin.Rol;

                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View("SakinDuzenle", guncelSakin);
        }

        [HttpGet]
        [Route("AidatBelirle")]
        public IActionResult AidatBelirle()
        {
            ViewBag.Sakinler = _context.Kullanicilar.ToList();
            return View("AidatBelirle");
        }

        [HttpPost]
        [Route("AidatBelirle")]
        public IActionResult AidatBelirle(AidatBorc yeniAidat)
        {
            try
            {
                yeniAidat.OdendiMi = false;
                yeniAidat.KullaniciAciklamasi = "-";
                yeniAidat.OdemeBildirimi = "-";
                if (yeniAidat.Ay.Year == 1) yeniAidat.Ay = DateTime.Now;

                _context.Aidatlar.Add(yeniAidat);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("SİSTEM HATASI: " + ex.Message);
            }
        }

        [Route("OdemeOnayla/{id}")]
        public IActionResult OdemeOnayla(int id)
        {
            var odenenAidat = _context.Aidatlar.Find(id);
            if (odenenAidat != null)
            {
                odenenAidat.OdendiMi = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}