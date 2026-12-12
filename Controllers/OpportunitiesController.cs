using Microsoft.AspNetCore.Mvc;

namespace CampusConnect.Controllers
{
    public class OpportunitiesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
