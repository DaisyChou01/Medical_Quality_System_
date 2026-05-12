using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyProject.Models;

namespace MyProject
{
    public class PermissionAttribute : ActionFilterAttribute
    {
        public string ExcludeRole { get; set; }
        public string Role { get; set; }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //1.檢查有無登入
            Employee user = context.HttpContext.Session.Get<Employee>("user");

            //2.沒登入的話,送到/Home/Index
            if (user == null)
            {
                //換頁
                context.Result =
                    new RedirectToActionResult("NoPermission", "Account", null);
                return;
            }

            if (!string.IsNullOrEmpty(ExcludeRole) && user.Role == ExcludeRole)
            {
                context.Result = new RedirectToActionResult("NoPermission", "Account", null);
                return;
            }

            //if (!string.IsNullOrEmpty(Role) && user.Role != Role)
            //{
            //    context.Result = new RedirectToActionResult("NoPermission", "Account", null);
            //    return;
            //}
            if (!string.IsNullOrEmpty(Role))
            {
                var allowedRoles = Role.Split(',').Select(r => r.Trim());

                // 如果使用者的角色「不在」允許名單內，就跳轉
                if (!allowedRoles.Contains(user.Role))
                {
                    context.Result = new RedirectToActionResult("NoPermission", "Account", null);
                    return;
                }
            }
            base.OnActionExecuting(context);
        }
    }
}
