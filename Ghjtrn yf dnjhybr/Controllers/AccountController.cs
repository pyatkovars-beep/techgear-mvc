using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ghjtrn_yf_dnjhybr.Models;

namespace Ghjtrn_yf_dnjhybr.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password)
        {
            email = (email ?? string.Empty).Trim().ToLower();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Заполните email и пароль.";
                return View();
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Пользователь с таким email уже зарегистрирован.";
                return View();
            }

            var user = new User
            {
                Email = email,
                Role = "User"
            };

            // Автоматическое хеширование пароля перед записью в БД
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Пример записи обычной cookie при регистрации
            Response.Cookies.Append("LastRegisteredUser", email, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = false,
                SameSite = SameSiteMode.Lax
            });

            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.LastUserCookie = Request.Cookies["LastRegisteredUser"];
            ViewBag.CustomCookieValue = Request.Cookies["CustomCookie"];
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            email = (email ?? string.Empty).Trim().ToLower();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ViewBag.Error = "Неверный email или пароль.";
                return View();
            }

            // Проверка пароля против сохранённого хеша
            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password ?? string.Empty);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Неверный email или пароль.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
                });

            Response.Cookies.Append("CustomCookie", $"LoggedIn:{user.Email}", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddHours(12),
                SameSite = SameSiteMode.Lax
            });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/SetCookie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetCookie(string cookieValue)
        {
            var value = string.IsNullOrWhiteSpace(cookieValue) ? "DemoValue_123" : cookieValue.Trim();

            Response.Cookies.Append("CustomCookie", value, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                SameSite = SameSiteMode.Lax
            });

            return RedirectToAction(nameof(Login));
        }

        // POST: /Account/DeleteCookie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCookie()
        {
            Response.Cookies.Delete("CustomCookie");
            Response.Cookies.Delete("LastRegisteredUser");
            return RedirectToAction(nameof(Login));
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Delete("CustomCookie");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}