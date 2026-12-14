using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ghjtrn_yf_dnjhybr.Models;

namespace Ghjtrn_yf_dnjhybr.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.BannerTitle = "Добро пожаловать в TechGear";
            ViewBag.BannerSubtitle = "Игровая периферия и комплектующие с доставкой";
            ViewBag.FeaturedCategories = new List<string> { "Мыши", "Клавиатуры", "Мониторы", "Гарнитуры" };
            return View();
        }

        [Route("promo-info")]
        public IActionResult Promo(string category)
        {
            ViewBag.SelectedCategory = string.IsNullOrEmpty(category) ? "Все категории" : category;
            ViewBag.DiscountCode = "STUDENT2026";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}