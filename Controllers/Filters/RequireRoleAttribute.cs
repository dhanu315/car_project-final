using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRMS.Controllers.Filters
{
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly string _role;
        public RequireRoleAttribute(string role)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var role = httpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || !string.Equals(role, _role, StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = httpContext.Request.Path });
            }
        }
    }
}

