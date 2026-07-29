using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;
using UsedBookMarket.Models;

namespace UsedBookMarket.Controllers
{
    [Authorize]
    public class SellController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public SellController(ApplicationDbContext db, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }

        private string CurrentUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Book model, IFormFile? imageFile)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();

            if (!ModelState.IsValid)
                return View(model);

            model.SellerUserId = CurrentUserId();
            model.IsSold = false;
            model.IsApproved = false;
            model.ApprovedAt = null;


            if (imageFile != null && imageFile.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("", "Only jpg, jpeg, png, webp allowed.");
                    return View(model);
                }

                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var fullPath = Path.Combine(uploads, fileName);

                using var fs = new FileStream(fullPath, FileMode.Create);
                await imageFile.CopyToAsync(fs);

                model.ImagePath = "/uploads/" + fileName;
            }

            _db.Books.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction("MyListings");
        }

        public async Task<IActionResult> MyListings()
        {
            var uid = CurrentUserId();
            var books = await _db.Books.Include(b => b.Category)
                .Where(b => b.SellerUserId == uid)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(books);
        }
    }
}
