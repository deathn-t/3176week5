using Microsoft.AspNetCore.Mvc;

namespace Week5Api.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
