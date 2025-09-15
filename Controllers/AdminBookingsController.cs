using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class AdminBookingsController : Controller
    {
        public IActionResult Index()
        {
            var list = new[]
            {
                new { Id=201, CustomerName="John", CustomerEmail="john@example.com", CarName="Toyota Corolla", StartDate=DateTime.Today, EndDate=DateTime.Today.AddDays(3), TotalDays=3, TotalAmount=6000m, Status="Pending", StatusBadgeClass="warning" }
            };
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var b = new { Id=id, CustomerName="John", CustomerEmail="john@example.com", CarName="Toyota Corolla", StartDate=DateTime.Today, EndDate=DateTime.Today.AddDays(3), TotalDays=3, TotalAmount=6000m, Status="Pending", StatusBadgeClass="warning" };
            return View(b);
        }

        public IActionResult Approve(int id) { TempData["Success"] = $"Booking #{id} approved."; return RedirectToAction("Index"); }
        public IActionResult Decline(int id) { TempData["Success"] = $"Booking #{id} declined."; return RedirectToAction("Index"); }
    }
}

