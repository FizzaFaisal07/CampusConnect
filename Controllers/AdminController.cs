using Microsoft.AspNetCore.Mvc;

namespace CampusConnect.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
