using Microsoft.AspNetCore.Mvc;

namespace PRG4_M3_P1_003.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
