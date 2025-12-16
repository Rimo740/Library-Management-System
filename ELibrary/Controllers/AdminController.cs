using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly LibraryDbContext _db;
    public AdminController(LibraryDbContext db) => _db = db;

    public IActionResult Index()
    {
        var books = _db.Books.ToList();
        var members = _db.Users.Count(u => u.Role == "Member");
        var lendingRequests = _db.Lendings.Count(l => l.Status == "Requested");
        var returnRequests = _db.Lendings.Count(l => l.Status == "Returned");
        var totalQuantity = books.Sum(b => b.Quantity);

        ViewBag.Books = books.Count;
        ViewBag.TotalQuantity = totalQuantity;
        ViewBag.Members = members;
        ViewBag.LendingRequests = lendingRequests;
        ViewBag.ReturnRequests = returnRequests;
        return View();
    }

    public IActionResult Books() => View(_db.Books.ToList());

    [HttpGet]
    public IActionResult AddBook() => View();

    [HttpPost]
    public IActionResult AddBook(string title, string author, int quantity)
    {
        _db.Books.Add(new Book { Title = title, Author = author, Quantity = quantity });
        _db.SaveChanges();
        return RedirectToAction("Books");
    }

    public IActionResult Members() => View(_db.Users.Where(u => u.Role == "Member").ToList());

    public IActionResult LendingRequests()
    {
        var requests = _db.Lendings.Include(l => l.Book).Include(l => l.User)
            .Where(l => l.Status == "Requested").ToList();
        return View(requests);
    }

    [HttpPost]
    public IActionResult ApproveLending(int id)
    {
        var lending = _db.Lendings.Find(id);
        if (lending != null)
        {
            lending.Status = "Approved";
            _db.SaveChanges();
        }
        return RedirectToAction("LendingRequests");
    }

    [HttpPost]
    public IActionResult RejectLending(int id)
    {
        var lending = _db.Lendings.Find(id);
        if (lending != null)
        {
            lending.Status = "Rejected";
            _db.SaveChanges();
        }
        return RedirectToAction("LendingRequests");
    }

    public IActionResult ReturnRequests()
    {
        var requests = _db.Lendings
            .Include(l => l.Book)
            .Include(l => l.User)
            .Where(l => l.Status == "Returned" && !l.IsAcknowledged)
            .ToList();
        return View(requests);
    }

    [HttpPost]
    public IActionResult AcknowledgeReturn(int id)
    {
        var lending = _db.Lendings.Find(id);
        if (lending != null)
        {
            lending.IsAcknowledged = true;
            _db.SaveChanges();
        }
        return RedirectToAction("ReturnRequests");
    }

}
