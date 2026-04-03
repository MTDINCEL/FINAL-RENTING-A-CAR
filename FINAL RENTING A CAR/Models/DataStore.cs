using System.Collections.Generic;

namespace FINAL_RENTING_A_CAR.Models
{
    public static class DataStore
    {
        public static List<User> Users = new List<User>();

        public static List<Car> Cars = new List<Car>
        {
            new Car { Id = 1, Brand = "Toyota", Model = "Corolla", DailyPrice = 1200, DepositPrice = 2000, IsAvailable = true, Transmission = "Otomatik", FuelType = "Benzin" },
            new Car { Id = 2, Brand = "Fiat", Model = "Egea", DailyPrice = 900, DepositPrice = 1500, IsAvailable = true, Transmission = "Manuel", FuelType = "Dizel" },
            new Car { Id = 3, Brand = "Volvo", Model = "S60", DailyPrice = 2000, DepositPrice = 3500, IsAvailable = true, Transmission = "Automatic", FuelType = "Dizel" },};

        // İŞTE EKSİK OLAN LİSTE BU:
        public static List<RentalRecord> Rentals = new List<RentalRecord>();
    }
}
