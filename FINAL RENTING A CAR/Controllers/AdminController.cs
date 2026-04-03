using Microsoft.AspNetCore.Mvc;
using FINAL_RENTING_A_CAR.Models;

namespace FINAL_RENTING_A_CAR.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            // Güvenlik: Giriş yapmamış veya admin olmayan birisi bu linki yazarsa kov!
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Auth");

            // İSTATİSTİKLERİ HESAPLA
            ViewBag.TotalEarnings = DataStore.Rentals.Sum(r => r.TotalPrice); // Toplam Kazanç
            ViewBag.RentedCarCount = DataStore.Cars.Count(c => !c.IsAvailable); // Kiradaki Araç Sayısı
            ViewBag.TotalUsers = DataStore.Users.Count; // Toplam Kayıtlı Üye

            // Admin panelinde hem araçları hem kullanıcıları görebiliriz
            return View();
        }
    }
}
