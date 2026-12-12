using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.ViewModels;

namespace CampusConnect.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    public AccountController(ApplicationDbContext db)=>_db = db;

    //register
    [HttpGet]
    public IActionResult Register()
    {
        if(HttpContext.Session.GetInt32("UserId")!=null)
            return RedirectToHomeByRole();
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel vm)
    {
        if(!ModelState.IsValid)
            return View(vm);                                  

        bool usernameTaken = _db.Logins.Any(l => l.StrUserName == vm.UserName);
        if(usernameTaken)
        {
            ModelState.AddModelError(nameof(vm.UserName),"That username is already taken.");
            return View(vm);                                  
        }

        var login = new Login
        {
            StrUserName = vm.UserName,
            StrUserPass = vm.Password,
            StrRole = "Student"
        };
        _db.Logins.Add(login);
        _db.SaveChanges();

        var profile=new StudentProfile
        {
            LoginId = login.PkId,
            FullName = vm.FullName,
            UniversityEmail = vm.UniversityEmail,
            Department = vm.Department,
            Semester = vm.Semester,
            Cgpa = vm.Cgpa,
            Skills = vm.Skills
        };
        _db.StudentProfiles.Add(profile);
        _db.SaveChanges();

        TempData["msg"]="Registration successful! Please log in.";
        return RedirectToAction(nameof(Login));
    }

    //login
    [HttpGet]
    public IActionResult Login(string? returnUrl= null)
    {
        if(HttpContext.Session.GetInt32("UserId")!= null)
            return RedirectToHomeByRole();
        return View(new LoginViewModel
        {
            ReturnUrl=returnUrl
        }
        );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel vm)
    {
        if(!ModelState.IsValid)
            return View(vm);                                   

        var user=_db.Logins.FirstOrDefault(l => l.StrUserName == vm.UserName && l.StrUserPass == vm.Password);                    
        if(user == null)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(vm);                                   
        }

        HttpContext.Session.SetInt32("UserId", user.PkId);
        HttpContext.Session.SetString("UserName", user.StrUserName);
        HttpContext.Session.SetString("Role", user.StrRole);

        if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return user.StrRole == "Admin"? RedirectToAction("Dashboard", "Admin"): RedirectToAction("Dashboard", "Student");
    }

    //logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToHomeByRole()
    {
        var role = HttpContext.Session.GetString("Role");
        return role == "Admin"? RedirectToAction("Dashboard", "Admin"): RedirectToAction("Dashboard", "Student");
    }
}