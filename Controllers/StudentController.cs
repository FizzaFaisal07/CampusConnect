using Microsoft.AspNetCore.Mvc;
namespace CampusConnect.Controllers;
public class StudentController : Controller
{
    public IActionResult Dashboard() => Content("Student Dashboard — coming next step.");
    public IActionResult Profile() => Content("Student Profile — coming next step.");
}