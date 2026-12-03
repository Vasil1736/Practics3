using Microsoft.AspNetCore.Mvc;
using ViewsApp.Models;

namespace ViewsApp.Controllers;

public class UsersController : Controller
{
    private const string AdminParameter = "df2323eoT";

    // Параметр передається в тілі POST-запиту (form field: parameter).
    [HttpPost]
    [Route("users/index")]
    public IActionResult Index([FromForm] string? parameter)
    {
        if (parameter != AdminParameter)
            return Unauthorized();

        var users = new List<string>
        {
            "admin@example.com",
            "user1@example.com",
            "user2@example.com"
        };

        return View(users);
    }

    [HttpGet]
    [Route("users/index")]
    public IActionResult IndexGet()
    {
        return Unauthorized();
    }
}
