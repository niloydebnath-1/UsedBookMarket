using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;

namespace UsedBookMarket.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index(string? q)
        {
            var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Categories = categories;

            var booksQuery = _db.Books
                .Include(b => b.Category)
                .Where(b => !b.IsSold && b.IsApproved)

                .OrderByDescending(b => b.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                booksQuery = booksQuery.Where(b =>
                    b.Title.Contains(q) || b.Author.Contains(q) || b.Category!.Name.Contains(q));
            }

            var books = await booksQuery.Take(24).ToListAsync();
            ViewBag.Query = q ?? "";
            return View(books);
        }
    }
}
