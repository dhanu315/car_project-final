using CRMS.ViewModels;
using CRMS.Models;
using Microsoft.AspNetCore.Mvc;
using CRMS.Controllers.Filters;

namespace CRMS.Controllers
{
    [RequireRole("Admin")]
    public class AdminDriversController : Controller
    {
        public AdminDriversController()
        {
            DriverStorage.InitializeSampleDrivers();
        }

        public IActionResult Index()
        {
            var allDrivers = DriverStorage.GetAllDrivers();
            var stats = new DriverStatsViewModel
            {
                TotalDrivers = allDrivers.Count,
                AvailableDrivers = allDrivers.Count(d => d.IsAvailable),
                NotAvailableDrivers = allDrivers.Count(d => !d.IsAvailable),
                AvailableDriversList = allDrivers.Where(d => d.IsAvailable).Select(d => new DriverListItemViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    PhoneNumber = d.PhoneNumber,
                    Location = d.Location,
                    ProfileImage = d.ProfileImage,
                    IsAvailable = d.IsAvailable
                }).ToList(),
                NotAvailableDriversList = allDrivers.Where(d => !d.IsAvailable).Select(d => new DriverListItemViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    PhoneNumber = d.PhoneNumber,
                    Location = d.Location,
                    ProfileImage = d.ProfileImage,
                    IsAvailable = d.IsAvailable
                }).ToList()
            };

            ViewBag.Drivers = allDrivers;
            return View(stats);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new DriverEditViewModel());
        }

        [HttpPost]
        public IActionResult Create(DriverEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var newDriver = new DriverViewModel
            {
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                LicenseNumber = model.LicenseNumber,
                Experience = model.Experience,
                Status = model.Status,
                RatePerDay = model.RatePerDay,
                ImageUrl = model.ImageUrl,
                Description = model.Description,
                NIC = model.NIC,
                Age = model.Age,
                DrivingLicense = model.DrivingLicense,
                Location = model.Location,
                ProfileImage = string.IsNullOrEmpty(model.ProfileImage) ? 
                    "/images/drivers/default-driver.jpg" : 
                    model.ProfileImage,
                DocumentView = string.IsNullOrEmpty(model.DocumentView) ? 
                    "/images/drivers/default-document.jpg" : 
                    model.DocumentView,
                IsAvailable = model.IsAvailable,
                CreatedDate = DateTime.Now
            };

            DriverStorage.AddDriver(newDriver);
            TempData["Success"] = $"Driver '{model.Name}' has been added successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                TempData["Error"] = "Driver not found.";
                return RedirectToAction("Index");
            }

            var editModel = new DriverEditViewModel
            {
                Id = driver.Id,
                Name = driver.Name,
                PhoneNumber = driver.PhoneNumber,
                Email = driver.Email,
                LicenseNumber = driver.LicenseNumber,
                Experience = driver.Experience,
                Status = driver.Status,
                RatePerDay = driver.RatePerDay,
                ImageUrl = driver.ImageUrl,
                Description = driver.Description,
                NIC = driver.NIC,
                Age = driver.Age,
                DrivingLicense = driver.DrivingLicense,
                Location = driver.Location,
                ProfileImage = driver.ProfileImage,
                DocumentView = driver.DocumentView,
                IsAvailable = driver.IsAvailable,
                CreatedDate = driver.CreatedDate
            };

            return View(editModel);
        }

        [HttpPost]
        public IActionResult Edit(DriverEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var driver = DriverStorage.GetDriverById(model.Id);
            if (driver == null)
            {
                TempData["Error"] = "Driver not found.";
                return RedirectToAction("Index");
            }

            driver.Name = model.Name;
            driver.PhoneNumber = model.PhoneNumber;
            driver.Email = model.Email;
            driver.LicenseNumber = model.LicenseNumber;
            driver.Experience = model.Experience;
            driver.Status = model.Status;
            driver.RatePerDay = model.RatePerDay;
            driver.ImageUrl = model.ImageUrl;
            driver.Description = model.Description;
            driver.NIC = model.NIC;
            driver.Age = model.Age;
            driver.DrivingLicense = model.DrivingLicense;
            driver.Location = model.Location;
            driver.ProfileImage = model.ProfileImage;
            driver.DocumentView = model.DocumentView;
            driver.IsAvailable = model.IsAvailable;

            DriverStorage.UpdateDriver(driver);
            TempData["Success"] = $"Driver '{model.Name}' has been updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                TempData["Error"] = "Driver not found.";
                return RedirectToAction("Index");
            }

            return View(driver);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                TempData["Error"] = "Driver not found.";
                return RedirectToAction("Index");
            }

            return View(driver);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                TempData["Error"] = "Driver not found.";
                return RedirectToAction("Index");
            }

            DriverStorage.DeleteDriver(id);
            TempData["Success"] = $"Driver '{driver.Name}' has been deleted successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleAvailability(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                return Json(new { success = false, message = "Driver not found." });
            }

            driver.IsAvailable = !driver.IsAvailable;
            DriverStorage.UpdateDriver(driver);
            var status = driver.IsAvailable ? "available" : "not available";
            
            return Json(new { 
                success = true, 
                message = $"Driver '{driver.Name}' is now {status}.",
                isAvailable = driver.IsAvailable,
                statusBadgeClass = driver.StatusBadgeClass
            });
        }
    }
}
