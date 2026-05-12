using Microsoft.AspNetCore.Mvc;

namespace MyProject.Controllers
{
    [Permission(ExcludeRole = "general")]
    [IsLogin]
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
