using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;

namespace UsedBookMarket.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BooksController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Category(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category == null) return NotFound();

            ViewBag.CategoryName = category.Name;

            var books = await _db.Books
                .Include(b => b.Category)
                .Where(b => b.CategoryId == id && !b.IsSold && b.IsApproved)

                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(books);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }
    }
}
