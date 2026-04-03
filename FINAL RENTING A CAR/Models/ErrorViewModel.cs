namespace FINAL_RENTING_A_CAR.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; } // Buraya ? ekle

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}