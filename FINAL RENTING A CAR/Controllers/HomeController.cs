using Microsoft.AspNetCore.Mvc;
using FINAL_RENTING_A_CAR.Models;
using System.Linq;

namespace FINAL_RENTING_A_CAR.Controllers
{
    // Buradaki ": Controller" kısmı çok önemli, RedirectToAction buradan gelir.
    public class HomeController : Controller
    {
        public IActionResult Index(string brandFilter, string transmissionFilter)
        {
            var loggedUser = HttpContext.Session.GetString("LoggedUser");
            if (string.IsNullOrEmpty(loggedUser))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Username = loggedUser;
            var filteredCars = DataStore.Cars.Where(c => c.IsAvailable).ToList();

            if (!string.IsNullOrEmpty(brandFilter))
                filteredCars = filteredCars.Where(c => c.Brand.Contains(brandFilter)).ToList();

            if (!string.IsNullOrEmpty(transmissionFilter))
                filteredCars = filteredCars.Where(c => c.Transmission == transmissionFilter).ToList();

            return View(filteredCars);
        }

        [HttpPost]
        public IActionResult Rent(int carId, DateTime startDate, DateTime endDate)
        {
            var car = DataStore.Cars.FirstOrDefault(c => c.Id == carId);
            if (car == null) return RedirectToAction("Index");

            int days = (endDate - startDate).Days;
            if (days <= 0) days = 1;

            decimal total = (car.DailyPrice * days) + car.DepositPrice;

            DataStore.Rentals.Add(new RentalRecord
            {
                Username = HttpContext.Session.GetString("LoggedUser"),
                CarId = carId,
                StartDate = startDate,
                EndDate = endDate,
                TotalPrice = total
            });

            car.IsAvailable = false;
            return View("Success", total);
        }
    }
}