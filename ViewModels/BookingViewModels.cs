namespace CRMS.ViewModels
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        public string CarName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string StatusBadgeClass { get; set; } = "secondary";
    }

    public class AdminBookingViewModel : BookingViewModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CarDetails { get; set; } = string.Empty;
    }
}

