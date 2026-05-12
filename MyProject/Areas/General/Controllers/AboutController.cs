using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;

namespace MyProject.Areas.General.Controllers
{
    [Area("General")]
    public class AboutController(MyProjectContext context) : Controller
    {
        private readonly MyProjectContext _context = context;
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }
    }
}
