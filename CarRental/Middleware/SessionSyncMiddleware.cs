using CarRental.Utilities;
using Microsoft.AspNetCore.Http;

namespace CarRental.Middleware
{
    public class SessionSyncMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionSyncMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Đồng bộ Session với static variables mỗi request
            if (context.Session != null)
            {
                Function._AccountId = Function.GetAccountId(context.Session);
                Function._CarOwnerAccountId = Function.GetCarOwnerAccountId(context.Session);
                Function._UserName = Function.GetUserName(context.Session);
                Function._Email = Function.GetEmail(context.Session);
                Function._address = Function.GetAddress(context.Session);
                Function._Phone = Function.GetPhone(context.Session);
                Function._Avatar = Function.GetAvatar(context.Session);
                Function._Message = Function.GetMessage(context.Session);

                // Bảo vệ tập trung toàn bộ khu vực /Admin (trừ /Admin/Login)
                var path = context.Request.Path.Value ?? string.Empty;
                if (path.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase) &&
                    !path.StartsWith("/Admin/Login", StringComparison.OrdinalIgnoreCase))
                {
                    if (!Function.IsLogin(context.Session) || !Function.IsAdmin(context.Session))
                    {
                        bool isAjax = string.Equals(
                            context.Request.Headers["X-Requested-With"].ToString(),
                            "XMLHttpRequest",
                            StringComparison.OrdinalIgnoreCase);
                        if (isAjax)
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return;
                        }
                        context.Response.Redirect("/Admin/Login");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}

