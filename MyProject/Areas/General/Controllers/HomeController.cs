using Microsoft.AspNetCore.Mvc;

namespace MyProject.Areas.General.Controllers
{
    [Area("General")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
