using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;

namespace MyProject.Areas.General.Controllers
{
    [Area("General")]
    public class LoginController(MyProjectContext context) : Controller
    {
        private readonly MyProjectContext _context = context;
    public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Employee msg)
        {
            Employee member =
               _context.Employees.
               FirstOrDefault(x => x.Name == msg.Name && x.Password == msg.Password);

            if (member != null)
            {
                //找到使用者
                //session
                HttpContext.Session.Set<Employee>("user", member);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                //沒找到使用
                ViewBag.ErrorMessage = "您的帳號或密碼不正確";
                return View(msg);
            }
        }

        public IActionResult Logout()
        {
            //Session清空
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

    }
}
