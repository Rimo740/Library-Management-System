using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AccountController : Controller
{
    private readonly LibraryDbContext _db;
    public AccountController(LibraryDbContext db) => _db = db;

    public IActionResult Login() => View();
    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        if (user == null)
        {
            ViewBag.Error = "Invalid credentials";
            return View();
        }
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Role", user.Role);
        if (user.Role == "Admin")
            return RedirectToAction("Index", "Admin");
        else
            return RedirectToAction("Index", "Member");
    }

    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Register(string name, string email, string password)
    {
        if (_db.Users.Any(u => u.Email == email))
        {
            ViewBag.Error = "Email already registered";
            return View();
        }
        var user = new User { Name = name, Email = email, Password = password, Role = "Member" };
        _db.Users.Add(user);
        _db.SaveChanges();
        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
