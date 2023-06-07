using Microsoft.AspNetCore.Builder;

namespace Youxel.Middlewares
{
    public static class MiddelwareExtensions
    {
        public static IApplicationBuilder UseUserStatusMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserStatusMiddleware>();
        }

        public static IApplicationBuilder UseReadRequestIdMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ReadRequestIdMiddleware>();
        }



    }

}
