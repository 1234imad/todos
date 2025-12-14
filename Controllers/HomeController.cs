using Microsoft.AspNetCore.Mvc;

namespace todos.Controllers
{
    public class HomeController : Controller
    {
       

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ToggleTheme()
        {
            var theme = Request.Cookies["theme"] ?? "light";
            theme = theme == "light" ? "dark" : "light";

            Response.Cookies.Append("theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30)
            });

            return Redirect(Request.Headers["Referer"].ToString());
        }
        public IActionResult Index()
        {
            ViewData["Theme"] = Request.Cookies["theme"] ?? "light";
            ViewData["Role"] = HttpContext.Session.GetString("role");
            ViewData["LastLogin"] = HttpContext.Session.GetString("lastLogin");

            return View();
        }

    }
}
