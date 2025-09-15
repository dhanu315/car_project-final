using CRMS.ViewModels;
using CRMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class AdminCarsController : Controller
    {
        public AdminCarsController()
        {
            // Initialize sample cars if not already done
            CarStorage.InitializeSampleCars();
        }

        public IActionResult Index()
        {
            var allCars = CarStorage.GetAllCars();
            var list = allCars.Select(car => new CarListItemViewModel
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                ImageUrl = car.ImageUrl,
                RatePerDay = car.RatePerDay,
                Seats = car.Seats
            }).ToList();
            
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new CarEditViewModel());

        [HttpPost]
        public IActionResult Create(CarEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var newCar = new CarDetailsViewModel
                {
                    Brand = model.Brand,
                    Model = model.Model,
                    ImageUrl = model.ImageUrl,
                    RatePerDay = model.RatePerDay,
                    Seats = model.Seats,
                    FuelType = model.FuelType,
                    Transmission = model.Transmission,
                    Description = model.Description
                };
                
                CarStorage.AddCar(newCar);
                TempData["Success"] = "Car created successfully.";
                return RedirectToAction("Index");
            }
            
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var car = CarStorage.GetCarById(id);
            if (car == null)
            {
                return NotFound();
            }
            
            var model = new CarEditViewModel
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
            
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CarEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var car = new CarDetailsViewModel
                {
                    Id = model.Id,
                    Brand = model.Brand,
                    Model = model.Model,
                    ImageUrl = model.ImageUrl,
                    RatePerDay = model.RatePerDay,
                    Seats = model.Seats,
                    FuelType = model.FuelType,
                    Transmission = model.Transmission,
                    Description = model.Description
                };
                
                CarStorage.UpdateCar(car);
                TempData["Success"] = "Car updated successfully.";
                return RedirectToAction("Index");
            }
            
            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var car = CarStorage.GetCarById(id);
            if (car == null)
            {
                return NotFound();
            }
            
            var model = new CarEditViewModel
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model
            };
            
            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            CarStorage.DeleteCar(id);
            TempData["Success"] = "Car deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}

