using CRMS.ViewModels;
using CRMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class CustomerDriversController : Controller
    {
        public CustomerDriversController()
        {
            // Initialize sample drivers if not already done
            DriverStorage.InitializeSampleDrivers();
        }

        public IActionResult Index()
        {
            var allDrivers = DriverStorage.GetAllDrivers();
            return View(allDrivers);
        }

        public IActionResult Details(int id)
        {
            var driver = DriverStorage.GetDriverById(id);
            if (driver == null)
            {
                return NotFound();
            }
            return View(driver);
        }

        public IActionResult Available()
        {
            var availableDrivers = DriverStorage.GetAvailableDrivers();
            return View(availableDrivers);
        }
    }
}
