using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.EntityFramework
{
    public static class EfServiceExtention
    {
        public static IServiceCollection AddYouxelDbContext<TContext>(this IServiceCollection services, Action<DbContextOptionsBuilder> optionsAction = null) where TContext :DbContext
        {
            services.AddDbContext<TContext>(optionsAction);

            services.AddScoped<DbContext, TContext>();

            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork<TContext>));

            return services;
        }
    }
}
