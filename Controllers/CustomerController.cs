using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}

