namespace CRMS.ViewModels
{
    public class DriverViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Status { get; set; } = "Available"; // Available, Busy, Offline
        public decimal RatePerDay { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // Additional properties for AdminDrivers views
        public int Age { get; set; }
        public string NIC { get; set; } = string.Empty;
        public string DrivingLicense { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string DocumentView { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public string StatusBadgeClass { get; set; } = "success";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class DriverEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Status { get; set; } = "Available";
        public decimal RatePerDay { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // Additional properties for AdminDrivers views
        public int Age { get; set; }
        public string NIC { get; set; } = string.Empty;
        public string DrivingLicense { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string DocumentView { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class DriverListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal RatePerDay { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class DriverStatsViewModel
    {
        public int TotalDrivers { get; set; }
        public int AvailableDrivers { get; set; }
        public int NotAvailableDrivers { get; set; }
        public List<DriverListItemViewModel> AvailableDriversList { get; set; } = new List<DriverListItemViewModel>();
        public List<DriverListItemViewModel> NotAvailableDriversList { get; set; } = new List<DriverListItemViewModel>();
    }
}