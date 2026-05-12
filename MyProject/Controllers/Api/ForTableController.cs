using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForTableController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
       

        [HttpGet]
        public IActionResult Get(string yearmonth, int deptId)
        {
            var data = _context.ViewOpdDoctorMonthlies
            .Where(x => x.YearMonth == yearmonth && x.DeptId == deptId)
            .OrderByDescending(x => x.TotalVisits)
            .Select(x => new {
                x.OpddocName,
                x.TotalVisits,
                x.FirstVisits,
                FirstVisitRate = x.TotalVisits == 0 ? 0 :
                                 Math.Round((double)(int)x.FirstVisits / (int)x.TotalVisits * 100, 1)
            })
            .ToList();

            return new JsonResult(data);
        }


    }
}
