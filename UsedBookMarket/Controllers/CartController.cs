using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;
using UsedBookMarket.Models;

namespace UsedBookMarket.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private string CurrentUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Index()
        {
            var uid = CurrentUserId();
            var items = await _db.CartItems
                .Include(c => c.Book)!.ThenInclude(b => b!.Category)
                .Where(c => c.UserId == uid)
                .ToListAsync();

            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int bookId, int qty = 1)
        {
            var uid = CurrentUserId();
            var book = await _db.Books.FindAsync(bookId);
            if (book == null || book.IsSold) return NotFound();

            var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.UserId == uid && c.BookId == bookId);
            if (existing != null)
            {
                existing.Quantity = Math.Min(50, existing.Quantity + Math.Max(1, qty));
            }
            else
            {
                _db.CartItems.Add(new CartItem { UserId = uid, BookId = bookId, Quantity = Math.Max(1, qty) });
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, int qty)
        {
            qty = Math.Max(1, Math.Min(50, qty));
            var uid = CurrentUserId();

            var item = await _db.CartItems.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == id && c.UserId == uid);
            if (item == null) return NotFound();

            item.Quantity = qty;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var uid = CurrentUserId();
            var item = await _db.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == uid);
            if (item == null) return NotFound();

            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
