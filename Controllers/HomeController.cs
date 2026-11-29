
using Microsoft.AspNetCore.Mvc;

namespace ViewsApp.Controllers
{
    public class HomeController : Controller
    {
        // Головна сторінка
        public IActionResult Index()
        {
            return View();
        }

        // Сторінка навігації
        public IActionResult SprintTasks()
        {
            return View();
        }

        // Сторінка привітання
        public IActionResult Greetings()
        {
            return View();
        }

        // Сторінка товарів
        public IActionResult ProductInfo()
        {
            return View();
        }

        // Сторінка супермаркетів
        public IActionResult SuperMarkets()
        {
            ViewBag.SuperMarkets = new List<string>
            {
                "АТБ",
                "Сільпо",
                "Фора",
                "Novus",
                "Metro"
            };

            return View();
        }

        // Сторінка списку покупок
        public IActionResult ShoppingList()
        {
            Dictionary<string, int> shoppingList = new Dictionary<string, int>
            {
                { "Bread", 2 },
                { "Milk", 3 },
                { "Eggs", 10 },
                { "Cheese", 1 },
                { "Apples", 5 }
            };

            return View(shoppingList);
        }

        // Сторінка кошика (GET)
        [HttpGet]
        public IActionResult ShoppingCart()
        {
            ViewBag.SuperMarkets = new List<string>
            {
                "АТБ",
                "Сільпо",
                "Фора",
                "Novus",
                "Metro"
            };

            ViewBag.Products = new List<string>
            {
                "Bread",
                "Milk",
                "Eggs",
                "Cheese",
                "Apples"
            };

            return View();
        }

        // Обробка замовлення (POST)
        [HttpPost]
        public IActionResult ShoppingCart(
            string name,
            string address,
            string phone,
            string supermarket,
            string deliveryDate,
            string[] products)
        {
            string selectedProducts = products != null
                ? string.Join(", ", products)
                : "No products selected";

            ViewBag.Message =
                $"Thank you, {name}! Your order will be delivered to {address}. " +
                $"Phone: {phone}. Supermarket: {supermarket}. " +
                $"Delivery date: {deliveryDate}. Products: {selectedProducts}";

            return View("OrderResult");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }

 
}
