using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForInTableController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
       

        [HttpGet]
        public IActionResult Get(string yearmonth, string deptname)
        {
            var data = _context.Inpts
            .Where(x => x.YearMonth == yearmonth && x.Department == deptname)
            .Select(x => new {
                x.YearMonth,
                x.Beds,
                x.Visits,
                x.BedDays,
                x.Alos,
                Deptname = x.Department,
                OccRateValue = Math.Round((double)x.OccRate * 100, 1)
            })
            .ToList();

            return new JsonResult(data);
        }


    }
}
