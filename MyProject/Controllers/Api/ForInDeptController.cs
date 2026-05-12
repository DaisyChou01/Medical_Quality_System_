using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MyProject.Models;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForInDeptController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        [HttpGet]
        public ActionResult<List<string>> Get()
        {
            var depts = _context.Inpts
                        .Select(d => d.Department)
                        .Distinct()
                        .ToList();
            return new JsonResult(depts);
        }
    }
}
