using Microsoft.AspNetCore.Mvc;

namespace ChatAIApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
