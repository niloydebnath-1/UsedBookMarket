using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;
using UsedBookMarket.Models;

namespace UsedBookMarket.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoriesController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var cats = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(cats);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {
            name = (name ?? "").Trim();
            if (name.Length < 2) return RedirectToAction("Index");

            if (!await _db.Categories.AnyAsync(c => c.Name == name))
            {
                _db.Categories.Add(new Category { Name = name });
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();

            // optional: prevent delete if books exist
            bool hasBooks = await _db.Books.AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
            {
                TempData["Err"] = "Cannot delete: category has books.";
                return RedirectToAction("Index");
            }

            _db.Categories.Remove(cat);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
