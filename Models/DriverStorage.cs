using CRMS.ViewModels;

namespace CRMS.Models
{
    public static class DriverStorage
    {
        private static List<DriverViewModel> _drivers = new List<DriverViewModel>();
        private static int _nextId = 1;

        public static List<DriverViewModel> GetAllDrivers()
        {
            return _drivers.ToList();
        }

        public static DriverViewModel? GetDriverById(int id)
        {
            return _drivers.FirstOrDefault(d => d.Id == id);
        }

        public static void AddDriver(DriverViewModel driver)
        {
            driver.Id = _nextId++;
            _drivers.Add(driver);
        }

        public static void UpdateDriver(DriverViewModel driver)
        {
            var existingDriver = _drivers.FirstOrDefault(d => d.Id == driver.Id);
            if (existingDriver != null)
            {
                existingDriver.Name = driver.Name;
                existingDriver.PhoneNumber = driver.PhoneNumber;
                existingDriver.Email = driver.Email;
                existingDriver.LicenseNumber = driver.LicenseNumber;
                existingDriver.Experience = driver.Experience;
                existingDriver.Status = driver.Status;
                existingDriver.RatePerDay = driver.RatePerDay;
                existingDriver.ImageUrl = driver.ImageUrl;
                existingDriver.Description = driver.Description;
            }
        }

        public static void DeleteDriver(int id)
        {
            var driver = _drivers.FirstOrDefault(d => d.Id == id);
            if (driver != null)
            {
                _drivers.Remove(driver);
            }
        }

        public static List<DriverViewModel> GetAvailableDrivers()
        {
            return _drivers.Where(d => d.Status == "Available").ToList();
        }

        // Add some sample drivers for testing
        public static void InitializeSampleDrivers()
        {
            if (_drivers.Count == 0)
            {
                AddDriver(new DriverViewModel
                {
                    Name = "Rajesh Kumar",
                    PhoneNumber = "+91 98765 43210",
                    Email = "rajesh.kumar@email.com",
                    LicenseNumber = "DL123456789",
                    Experience = "8 years",
                    Status = "Available",
                    RatePerDay = 800,
                    ImageUrl = "https://tse2.mm.bing.net/th/id/OIP.jKtx3IGLO-cdO6p8YEMP7AHaE8?w=1000&h=667&rs=1&pid=ImgDetMain&o=7&rm=3",
                    Description = "Experienced driver with excellent knowledge of city routes. Speaks Tamil, English, and Hindi.",

                    Age = 35,
                    NIC = "123456789V",
                    DrivingLicense = "DL123456789",
                    Location = "Chennai",
                    ProfileImage = "/images/drivers/rajesh-kumar.jpg",
                    DocumentView = "Verified",
                    IsAvailable = true,
                    StatusBadgeClass = "success",
                    CreatedDate = DateTime.Now.AddDays(-30)
                });

                AddDriver(new DriverViewModel
                {
                    Name = "Suresh Babu",
                    PhoneNumber = "+91 98765 43211",
                    Email = "suresh.babu@email.com",
                    LicenseNumber = "DL123456790",
                    Experience = "5 years",
                    Status = "Available",
                    RatePerDay = 700,
                    ImageUrl = "/images/drivers/suresh-babu.jpg",
                    Description = "Professional driver specializing in long-distance trips. Very punctual and reliable.",
                    Age = 28,
                    NIC = "123456790V",
                    DrivingLicense = "DL123456790",
                    Location = "Chennai",
                    ProfileImage = "/images/drivers/suresh-babu.jpg",
                    DocumentView = "Verified",
                    IsAvailable = true,
                    StatusBadgeClass = "success",
                    CreatedDate = DateTime.Now.AddDays(-30)
                });

                AddDriver(new DriverViewModel
                {
                    Name = "Kumaravel",
                    PhoneNumber = "+91 98765 43212",
                    Email = "kumaravel@email.com",
                    LicenseNumber = "DL123456791",
                    Experience = "12 years",
                    Status = "Busy",
                    RatePerDay = 1000,
                    ImageUrl = "/images/drivers/kumaravel.jpg",
                    Description = "Senior driver with extensive experience in luxury car handling. Available for premium services.",
                    Age = 42,
                    NIC = "123456791V",
                    DrivingLicense = "DL123456791",
                    Location = "Chennai",
                    ProfileImage = "/images/drivers/kumaravel.jpg",
                    DocumentView = "Verified",
                    IsAvailable = false,
                    StatusBadgeClass = "warning",
                    CreatedDate = DateTime.Now.AddDays(-25)
                });

                AddDriver(new DriverViewModel
                {
                    Name = "Mohan Raj",
                    PhoneNumber = "+91 98765 43213",
                    Email = "mohan.raj@email.com",
                    LicenseNumber = "DL123456792",
                    Experience = "6 years",
                    Status = "Available",
                    RatePerDay = 750,
                    ImageUrl = "/images/drivers/mohan-raj.jpg",
                    Description = "Friendly driver with good communication skills. Perfect for family trips and city tours.",
                    Age = 31,
                    NIC = "123456792V",
                    DrivingLicense = "DL123456792",
                    Location = "Chennai",
                    ProfileImage = "/images/drivers/mohan-raj.jpg",
                    DocumentView = "Verified",
                    IsAvailable = true,
                    StatusBadgeClass = "success",
                    CreatedDate = DateTime.Now.AddDays(-30)
                });

                AddDriver(new DriverViewModel
                {
                    Name = "Vijay Anand",
                    PhoneNumber = "+91 98765 43214",
                    Email = "vijay.anand@email.com",
                    LicenseNumber = "DL123456793",
                    Experience = "4 years",
                    Status = "Available",
                    RatePerDay = 650,
                    ImageUrl = "/images/drivers/vijay-anand.jpg",
                    Description = "Young and energetic driver with modern driving techniques. Great for short city trips.",
                    Age = 26,
                    NIC = "123456793V",
                    DrivingLicense = "DL123456793",
                    Location = "Chennai",
                    ProfileImage = "/images/drivers/vijay-anand.jpg",
                    DocumentView = "Verified",
                    IsAvailable = true,
                    StatusBadgeClass = "success",
                    CreatedDate = DateTime.Now.AddDays(-30)
                });
            }
        }
    }
}
