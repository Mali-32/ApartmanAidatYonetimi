using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ApartmanAidatYonetimi.Data;
using ApartmanAidatYonetimi.Models;
using System.Linq;

namespace ApartmanAidatYonetimi.Controllers
{
    [Route("AidatSistemi")] 
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("/")] 
        [Route("Giris")]
        public IActionResult Login() => View("Login");

        [HttpPost]
        [Route("Giris")]
        public IActionResult Login(string email, string sifre)
        {
            var user = _context.Kullanicilar.FirstOrDefault(u => u.Email == email && u.Sifre == sifre);

            if (user != null)
            {
                if (user.Email.ToLower() == "admin@site.com")
                {
                    user.Rol = "Admin";
                    _context.SaveChanges();
                }

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Rol);
                HttpContext.Session.SetString("UserName", user.Ad + " " + user.Soyad);

                if (user.Rol == "Admin") return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Kullanici");
            }

            ViewBag.Hata = "E-posta veya şifre hatalı!";
            return View("Login");
        }

        [HttpGet]
        [Route("Kayit")]
        public IActionResult Register() => View("Register");

        [HttpPost]
        [Route("Kayit")]
        public IActionResult Register(AppUser yeniSakin)
        {
            if (yeniSakin.Email != null && yeniSakin.Email.ToLower() == "admin@site.com")
            {
                yeniSakin.Rol = "Admin";
            }
            else
            {
                yeniSakin.Rol = "Kullanici";
            }

            ModelState.Remove("Rol");
            ModelState.Remove("Telefon");

            if (ModelState.IsValid)
            {
                _context.Kullanicilar.Add(yeniSakin);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View("Register", yeniSakin);
        }

        [Route("Cikis")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}