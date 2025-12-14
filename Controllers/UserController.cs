using Microsoft.AspNetCore.Mvc;

namespace todos.Controllers
{
    public class UserController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string login, string password)
        {
            if (login == "admin" && password == "123")
            {
                HttpContext.Session.SetString("user", login);
                HttpContext.Session.SetString("role", "Admin");
                HttpContext.Session.SetString("lastLogin", DateTime.Now.ToString("g"));
                return RedirectToAction("Index", "Todo");
            }
            else if (login == "user" && password == "456")
            {
                HttpContext.Session.SetString("user", login);
                HttpContext.Session.SetString("role", "User");
                HttpContext.Session.SetString("lastLogin", DateTime.Now.ToString("g"));
                return RedirectToAction("Index", "Todo");
            }

            ViewBag.Error = "Login incorrect";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
