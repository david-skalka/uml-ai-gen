using Serilog.Context;

namespace UmlAiGenApi.Middleware;

public class LogIdentityMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await next(context);
            return;
        }

        using (LogContext.PushProperty("UserName", context.User.Identity.Name!))
        {
            await next(context);
        }
    }
}
