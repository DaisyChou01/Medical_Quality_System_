using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Runtime.InteropServices;

namespace MyProject.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForInYMController(MyProjectContext context) : ControllerBase
    {
        private readonly MyProjectContext _context = context;
        [HttpGet]
        public ActionResult<List<string>> Get()
        {
            var options = _context.Yms
                    .Select(x => x.Yearmonth)
                    .ToList();

            return options;
        }


    }
}
