using CRMS.ViewModels;

namespace CRMS.Models
{
    public static class CarStorage
    {
        private static List<CarDetailsViewModel> _cars = new List<CarDetailsViewModel>();
        private static int _nextId = 1;

        public static List<CarDetailsViewModel> GetAllCars()
        {
            return _cars.ToList();
        }

        public static CarDetailsViewModel? GetCarById(int id)
        {
            return _cars.FirstOrDefault(c => c.Id == id);
        }

        public static void AddCar(CarDetailsViewModel car)
        {
            car.Id = _nextId++;
            _cars.Add(car);
        }

        public static void UpdateCar(CarDetailsViewModel car)
        {
            var existingCar = _cars.FirstOrDefault(c => c.Id == car.Id);
            if (existingCar != null)
            {
                existingCar.Brand = car.Brand;
                existingCar.Model = car.Model;
                existingCar.ImageUrl = car.ImageUrl;
                existingCar.RatePerDay = car.RatePerDay;
                existingCar.Seats = car.Seats;
                existingCar.FuelType = car.FuelType;
                existingCar.Transmission = car.Transmission;
                existingCar.Description = car.Description;
            }
        }

        public static void DeleteCar(int id)
        {
            var car = _cars.FirstOrDefault(c => c.Id == id);
            if (car != null)
            {
                _cars.Remove(car);
            }
        }

        // Add some sample cars for testing
        public static void InitializeSampleCars()
        {
            if (_cars.Count == 0)
            {
                AddCar(new CarDetailsViewModel
                {
                    Brand = "Toyota",
                    Model = "Corolla",
                    ImageUrl = "https://th.bing.com/th/id/R.b0010b42762bc69b77243e59e0c591d3?rik=ROI9JonTrUC%2f5Q&riu=http%3a%2f%2fafricaautomotive.dk%2fwp-content%2fuploads%2f2016%2f06%2ftoyota-corolla-01.jpg&ehk=pn1p%2fjd6Qhlxn%2f54JY9ES2aJ2w8zfZCg3QUp5YLBT24%3d&risl=&pid=ImgRaw&r=0",
                    RatePerDay = 2000,
                    Seats = 5,
                    FuelType = "Petrol",
                    Transmission = "Automatic",
                    Description = "Comfortable and reliable sedan perfect for city driving."
                });

                AddCar(new CarDetailsViewModel
                {
                    Brand = "Hyundai",
                    Model = "i20",
                    ImageUrl = "https://tse4.mm.bing.net/th/id/OIP.1x31zoPMLe-z70-Rn0jBDgHaEA?rs=1&pid=ImgDetMain&o=7&rm=3",
                    RatePerDay = 1800,
                    Seats = 5,
                    FuelType = "Petrol",
                    Transmission = "Manual",
                    Description = "Compact hatchback with great fuel efficiency."
                });

                AddCar(new CarDetailsViewModel
                {
                    Brand = "Maruti Suzuki",
                    Model = "Swift",
                    ImageUrl = "https://tse2.mm.bing.net/th/id/OIP.mOTmUaNJNgGk7YwqeNUovwHaEK?rs=1&pid=ImgDetMain&o=7&rm=3",
                    RatePerDay = 1600,
                    Seats = 5,
                    FuelType = "Petrol",
                    Transmission = "Manual",
                    Description = "Popular hatchback with excellent mileage and low maintenance."
                });

                AddCar(new CarDetailsViewModel
                {
                    Brand = "Honda",
                    Model = "City",
                    ImageUrl = "https://tse3.mm.bing.net/th/id/OIP.SaMwt7CE-iAFdjfrJsHYKAHaEb?w=893&h=534&rs=1&pid=ImgDetMain&o=7&rm=3",
                    RatePerDay = 2200,
                    Seats = 5,
                    FuelType = "Petrol",
                    Transmission = "Automatic",
                    Description = "Premium sedan with advanced features and comfortable ride."
                });

                AddCar(new CarDetailsViewModel
                {
                    Brand = "Tata",
                    Model = "Nexon EV",
                    ImageUrl = "https://www.carscoops.com/wp-content/uploads/2023/01/Tata-Harrier-EV-Concept-1.jpg",
                    RatePerDay = 2500,
                    Seats = 5,
                    FuelType = "Electric",
                    Transmission = "Automatic",
                    Description = "Electric SUV with zero emissions and modern technology."
                });
            }
        }
    }
}
