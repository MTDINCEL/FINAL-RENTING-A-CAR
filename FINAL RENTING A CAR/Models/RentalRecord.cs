using System;

namespace FINAL_RENTING_A_CAR.Models
{
    public class RentalRecord
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
