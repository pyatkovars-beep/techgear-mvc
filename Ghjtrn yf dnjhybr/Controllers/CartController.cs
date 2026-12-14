using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Ghjtrn_yf_dnjhybr.Models;

namespace Ghjtrn_yf_dnjhybr.Controllers
{
    public class CartController : Controller
    {
        private const string CartCookieName = "TechGearCart";
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var raw = Request.Cookies[CartCookieName];
            if (string.IsNullOrWhiteSpace(raw))
                return new List<CartItem>();

            try
            {
                return JsonSerializer.Deserialize<List<CartItem>>(raw) ?? new List<CartItem>();
            }
            catch
            {
                return new List<CartItem>();
            }
        }

        private void SaveCart(List<CartItem> cart)
        {
            var json = JsonSerializer.Serialize(cart);
            Response.Cookies.Append(CartCookieName, json, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TotalSum = cart.Sum(x => x.Total);
            ViewBag.TotalCount = cart.Sum(x => x.Quantity);
            return View(cart);
        }

        // POST: /Cart/Add/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(x => x.ProductId == product.Id);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Brand = product.Brand,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/ChangeQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeQuantity(int productId, int delta)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity += delta;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductId == productId);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            Response.Cookies.Delete(CartCookieName);
            return RedirectToAction(nameof(Index));
        }
    }
}