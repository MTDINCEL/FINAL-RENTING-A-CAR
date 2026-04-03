namespace FINAL_RENTING_A_CAR.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string? Brand { get; set; } // ? işareti uyarıyı kaldırır
        public string? Model { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal DepositPrice { get; set; }
        public bool IsAvailable { get; set; }
        public string? Transmission { get; set; }
        public string? FuelType { get; set; }
        public string? ImageUrl { get; set; }
    }
}