using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForInLineController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        [HttpGet]
        public IActionResult Get(string startYM, string endYM, string deptname)
        {
            var data = _context.Inpts
                .Where(x => x.Department == deptname &&
                            x.YearMonth.CompareTo(startYM) >= 0 &&
                            x.YearMonth.CompareTo(endYM) <= 0)
                .GroupBy(x => x.YearMonth)
                .Select(g => new
                {
                    YearMonth = g.Key,
                    TotalInVisits = g.Sum(x => (int)x.Visits),
                    TotalBedDays = g.Sum(x => (int)x.BedDays),
                    OccRate = Math.Round(g.Average(x => (double)x.OccRate) * 100, 1),
                    ALOS = g.Sum(x => (int)x.BedDays) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.BedDays) / g.Sum(x => (int)x.Visits), 1)

                })
                .OrderBy(x => x.YearMonth)
                .ToList();

            return new JsonResult(new
            {
                labels = data.Select(t => t.YearMonth),
                values1 = data.Select(t => t.TotalInVisits),
                values2 = data.Select(t => t.TotalBedDays),
                values3 = data.Select(t => t.OccRate),
                values4 = data.Select(t => t.ALOS)
            });
        }

      


    }
}
