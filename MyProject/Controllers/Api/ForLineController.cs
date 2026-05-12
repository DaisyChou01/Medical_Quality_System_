using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForLineController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        [HttpGet]
        public IActionResult Get(string startYM, string endYM, int deptId)
        {
            var data = _context.ViewOpdDoctorMonthlies
                .Where(x => x.DeptId == deptId &&
                            x.YearMonth.CompareTo(startYM) >= 0 &&
                            x.YearMonth.CompareTo(endYM) <= 0)
                .GroupBy(x => x.YearMonth)
                .Select(g => new
                {
                    YearMonth = g.Key,
                    TotalVisits = g.Sum(x => (int)x.TotalVisits),
                    FirstVisits = g.Sum(x => (int)x.FirstVisits),
                    FirstVisitRate = g.Sum(x => (int)x.TotalVisits) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.FirstVisits) / g.Sum(x => (int)x.TotalVisits) * 100, 1)

                })
                .OrderBy(x => x.YearMonth)
                .ToList();

            return new JsonResult(new
            {
                labels = data.Select(t => t.YearMonth),
                values1 = data.Select(t => t.TotalVisits),
                values2 = data.Select(t => t.FirstVisits),
                values3 = data.Select(t => t.FirstVisitRate)
            });
        }

      


    }
}
