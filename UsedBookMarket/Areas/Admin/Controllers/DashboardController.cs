using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;

namespace UsedBookMarket.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            ViewBag.PendingCount = await _db.Books.CountAsync(b => !b.IsApproved);
            ViewBag.TotalBooks = await _db.Books.CountAsync();
            ViewBag.TotalUsers = await _db.Users.CountAsync();
            return View();
        }

        public async Task<IActionResult> PendingBooks()
        {
            var books = await _db.Books
                .Include(b => b.Category)
                .Where(b => !b.IsApproved)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(books);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();

            book.IsApproved = true;
            book.ApprovedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return RedirectToAction("PendingBooks");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();

            return RedirectToAction("PendingBooks");
        }
    }
}
