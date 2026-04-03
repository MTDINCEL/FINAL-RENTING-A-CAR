using Microsoft.AspNetCore.Mvc;
using FINAL_RENTING_A_CAR.Models;

namespace FINAL_RENTING_A_CAR.Controllers
{
    public class AuthController : Controller
    {
        // GİRİŞ SAYFASINI AÇAR (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // GİRİŞ FORMUNU İŞLER (POST)
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Kullanıcıyı bul
            var user = DataStore.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Giriş başarılı: Bilgileri Session'a kaydet
                HttpContext.Session.SetString("LoggedUser", user.Username);
                HttpContext.Session.SetString("UserRole", user.IsAdmin ? "Admin" : "Customer");

                // Role göre yönlendir
                if (user.IsAdmin)
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }

            // Hata varsa mesaj göster
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        // KAYIT SAYFASINI AÇAR (GET)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // KAYIT FORMUNU İŞLER (POST)
        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            if (DataStore.Users.Any(u => u.Username == username))
            {
                ViewBag.Error = "Bu kullanıcı adı zaten mevcut!";
                return View();
            }

            // Yeni kullanıcıyı listeye ekle
            DataStore.Users.Add(new User
            {
                Id = DataStore.Users.Count + 1,
                Username = username,
                Password = password,
                IsAdmin = false
            });

            return RedirectToAction("Login");
        }

        // ÇIKIŞ İŞLEMİ
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
