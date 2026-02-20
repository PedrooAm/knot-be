using API.Services;

namespace API.Middlewares
{
    public class CurrentUserMiddleware(RequestDelegate next)
    {
        public async Task Invoke(HttpContext context, ICurrentUserService currentUserService)
        {
            var isAuthenticated = context.User.Identity!.IsAuthenticated;

            if (isAuthenticated)
            {
                await currentUserService.AuthenticateUser(context.User);
            }

            await next(context);
        }
    }

    public static class CurrentUserMiddlewareExtensions
    {
        public static IApplicationBuilder UseCurrentUserMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CurrentUserMiddleware>();
        }
    }

}
