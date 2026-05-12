using Microsoft.AspNetCore.Mvc;
using MyProject.Models;


namespace MyProject.Controllers
{
    public class BaseController : Controller
    {
        public string wwwrootPath
        {
            get
            {
                var env = HttpContext.RequestServices
                         .GetRequiredService<IWebHostEnvironment>();

                return env.WebRootPath;
            }
        }

        public Employee User
        {
            get
            {
                return HttpContext.Session.Get<Employee>("user");
            }
        }

        public bool IsLogin
        {
            get
            {
                return HttpContext.Session.Get<Employee>("user") != null;
            }
        }

    }
}
