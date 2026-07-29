using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedBookMarket.Data;
using UsedBookMarket.Models;

namespace UsedBookMarket.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private string CurrentUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Checkout(int? buyNowBookId)
        {
            // If buyNowBookId is present, we show single-book checkout; else cart checkout.
            ViewBag.BuyNowBookId = buyNowBookId;

            if (buyNowBookId.HasValue)
            {
                var b = await _db.Books.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == buyNowBookId.Value);
                if (b == null || b.IsSold) return NotFound();
                return View(b);
            }

            var uid = CurrentUserId();
            var cart = await _db.CartItems.Include(c => c.Book)!.Where(c => c.UserId == uid).ToListAsync();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string deliveryAddress, string paymentMethod, int? buyNowBookId)
        {
            deliveryAddress = (deliveryAddress ?? "").Trim();
            paymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? "CashOnDelivery" : paymentMethod.Trim();

            if (deliveryAddress.Length < 10)
            {
                TempData["Err"] = "Please enter a valid delivery address (min 10 characters).";
                return RedirectToAction("Checkout", new { buyNowBookId });
            }

            var uid = CurrentUserId();

            List<(Book book, int qty)> lines = new();

            if (buyNowBookId.HasValue)
            {
                var book = await _db.Books.FindAsync(buyNowBookId.Value);
                if (book == null || book.IsSold) return NotFound();
                lines.Add((book, 1));
            }
            else
            {
                var cart = await _db.CartItems.Include(c => c.Book).Where(c => c.UserId == uid).ToListAsync();
                if (!cart.Any())
                {
                    TempData["Err"] = "Your cart is empty.";
                    return RedirectToAction("Checkout");
                }

                foreach (var c in cart)
                {
                    if (c.Book == null || c.Book.IsSold) continue;
                    lines.Add((c.Book, c.Quantity));
                }
            }

            if (!lines.Any()) return BadRequest("No valid items.");

            var order = new Order
            {
                BuyerUserId = uid,
                DeliveryAddress = deliveryAddress,
                PaymentMethod = paymentMethod
            };

            decimal total = 0;
            foreach (var (book, qty) in lines)
            {
                order.Items.Add(new OrderItem
                {
                    BookId = book.Id,
                    UnitPrice = book.Price,
                    Quantity = qty,
                    SellerUserId = book.SellerUserId
                });

                total += book.Price * qty;

                // mark book sold (simple used-book logic)
                book.IsSold = true;
            }
            order.TotalAmount = total;

            _db.Orders.Add(order);

            // clear cart if it was cart checkout
            if (!buyNowBookId.HasValue)
            {
                var cartItems = _db.CartItems.Where(c => c.UserId == uid);
                _db.CartItems.RemoveRange(cartItems);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("OrderHistory");
        }

        public async Task<IActionResult> OrderHistory()
        {
            var uid = CurrentUserId();
            var orders = await _db.Orders
                .Include(o => o.Items)!.ThenInclude(i => i.Book)
                .Where(o => o.BuyerUserId == uid)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> SellingHistory()
        {
            var uid = CurrentUserId();

            // items where current user was seller
            var soldItems = await _db.OrderItems
                .Include(i => i.Order)
                .Include(i => i.Book)
                .Where(i => i.SellerUserId == uid)
                .OrderByDescending(i => i.Order!.CreatedAt)
                .ToListAsync();

            return View(soldItems);
        }
    }
}
