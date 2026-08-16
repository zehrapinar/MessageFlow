using Microsoft.AspNetCore.Mvc;

namespace MessageFlow.Controllers
{
    public class LandingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}