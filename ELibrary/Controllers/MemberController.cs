using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class MemberController : Controller
{
    private readonly LibraryDbContext _db;
    public MemberController(LibraryDbContext db) => _db = db;

    private int GetUserId() => HttpContext.Session.GetInt32("UserId") ?? 0;

    public IActionResult Index()
    {
        var userId = GetUserId();
        var lentBooks = _db.Lendings.Count(l => l.UserId == userId && l.Status == "Approved");
        var readBooks = _db.Lendings.IgnoreQueryFilters()
            .Count(l => l.UserId == userId && l.Status == "Returned");
        var availableBooks = _db.Books.Count();

        ViewBag.LentBooks = lentBooks;
        ViewBag.ReadBooks = readBooks;
        ViewBag.AvailableBooks = availableBooks;
        return View();
    }

    public IActionResult LentBooks()
    {
        var userId = GetUserId();
        var books = _db.Lendings.Include(l => l.Book)
            .Where(l => l.UserId == userId && l.Status == "Approved").ToList();
        return View(books);
    }

    public IActionResult ReadBooks()
    {
        var userId = GetUserId();
        var books = _db.Lendings
            .Include(l => l.Book)
            .Where(l => l.UserId == userId && l.Status == "Returned" && l.IsAcknowledged)
            .ToList();
        return View(books);
    }

    public IActionResult AvailableBooks()
    {
        var userId = GetUserId();
        var books = _db.Books.ToList();
        return View(books);
    }

    [HttpPost]
    public IActionResult Borrow(int bookId)
    {
        var userId = GetUserId();
        var book = _db.Books.Include(b => b.Lendings).FirstOrDefault(b => b.Id == bookId);
        if (book == null) return RedirectToAction("AvailableBooks");

        var borrowedCount = _db.Lendings.Count(l => l.BookId == bookId && l.Status == "Approved");
        if (borrowedCount >= book.Quantity)
        {
            TempData["Error"] = "All copies are currently borrowed.";
            return RedirectToAction("AvailableBooks");
        }

        _db.Lendings.Add(new Lending
        {
            BookId = bookId,
            UserId = userId,
            RequestDate = DateTime.Now,
            Status = "Requested"
        });
        _db.SaveChanges();
        return RedirectToAction("LentBooks");
    }

    [HttpPost]
    public IActionResult Return(int lendingId)
    {
        var lending = _db.Lendings.Find(lendingId);
        if (lending != null && lending.Status == "Approved")
        {
            lending.Status = "Returned";
            lending.ReturnDate = DateTime.Now;
            _db.SaveChanges();
        }
        return RedirectToAction("LentBooks");
    }
}
