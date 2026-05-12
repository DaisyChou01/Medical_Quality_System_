using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyProject.Models;

namespace MyProject
{
    public class IsLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //1.檢查有無登入
            Employee user = context.HttpContext.Session.Get<Employee>("user");

            //2.沒登入的話,送到/Home/Index
            if (user == null)
            {
                var currentArea = context.RouteData.Values["area"]?.ToString();
                if (currentArea == "General")
                {
                    context.Result = new RedirectToActionResult("Index", "Login", new { area = "General" });
                }
                else
                {
                    context.Result =
                    //new RedirectToActionResult("Login", "Account", null);
                    new RedirectToActionResult("Login", "Account", new { area = "" });

                }
            }
            base.OnActionExecuting(context);

        }
    }
}
