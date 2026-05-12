using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForYMController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        //[HttpGet("{yearmonth}")]
        [HttpGet]
        public ActionResult<List<string>> Get()
        {
            var options = _context.ViewOpdDoctorMonthlies
                    .Select(x => x.YearMonth)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

            return options;
        }


    }
}
