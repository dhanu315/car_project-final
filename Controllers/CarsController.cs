using Microsoft.AspNetCore.Mvc;
using CRMS.Models;
using CRMS.ViewModels;

namespace CRMS.Controllers
{
    public class CarsController : Controller
    {
        public CarsController()
        {
            // Initialize sample cars if not already done
            CarStorage.InitializeSampleCars();
        }

        public IActionResult Index(int page = 1)
        {
            ViewBag.Page = page;
            ViewBag.HasMore = true;
            
            // Get all cars from storage
            var allCars = CarStorage.GetAllCars();
            
            // Convert to the format expected by the view
            var cars = allCars.Select(car => new
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                ImageUrl = car.ImageUrl,
                RatePerDay = car.RatePerDay,
                Seats = car.Seats,
                FuelType = car.FuelType,
                Transmission = car.Transmission
            }).ToList();
            
            return View(cars);
        }

        public IActionResult Details(int id)
        {
            var car = CarStorage.GetCarById(id);
            if (car == null)
            {
                return NotFound();
            }
            
            // Convert to the format expected by the view
            var carDetails = new 
            { 
                Id = car.Id,
                Brand = car.Brand, 
                Model = car.Model, 
                ImageUrl = car.ImageUrl, 
                RatePerDay = car.RatePerDay, 
                Seats = car.Seats, 
                FuelType = car.FuelType, 
                Transmission = car.Transmission, 
                Description = car.Description 
            };
            
            return View(carDetails);
        }
    }
}

