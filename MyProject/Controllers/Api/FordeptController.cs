using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;
using Newtonsoft.Json.Linq;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class FordeptController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        [HttpGet]
        public ActionResult<List<string>> Get()
        {
            var depts = _context.DeptTables
                        .Where(d => d.DeptId != 100 && d.DeptId != 200)
                        .Select(d => new { d.DeptId,d.DeptName })
                        .ToList();
            return new JsonResult(depts);
        }

        

    }
}
