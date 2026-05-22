using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ApartmanAidatYonetimi.Data;
using ApartmanAidatYonetimi.Models;
using System.Linq;

namespace ApartmanAidatYonetimi.Controllers
{
    [Route("AidatSistemi/Sakin-Paneli")] 
    public class KullaniciController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KullaniciController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null) return RedirectToAction("Login", "Account");

            var girisYapanKullanici = _context.Kullanicilar.Find(userId);
            ViewBag.KullaniciBilgisi = girisYapanKullanici;

            var kullaniciAidatlari = _context.Aidatlar.Where(a => a.AppUserId == userId).ToList();

            return View("Index", kullaniciAidatlari);
        }

        [HttpGet]
        [Route("BildirimYap/{id}")]
        public IActionResult BildirimYap(int id)
        {
            var aidat = _context.Aidatlar.Find(id);
            if (aidat == null) return NotFound();
            return View("BildirimYap", aidat);
        }

        [HttpPost]
        [Route("BildirimYap/{id?}")]
        public IActionResult BildirimYap(AidatBorc guncelAidat)
        {
            var veritabanindakiAidat = _context.Aidatlar.Find(guncelAidat.Id);
            if (veritabanindakiAidat != null)
            {
                veritabanindakiAidat.KullaniciAciklamasi = guncelAidat.KullaniciAciklamasi;
                veritabanindakiAidat.OdemeBildirimi = guncelAidat.OdemeBildirimi;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}