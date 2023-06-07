using Microsoft.Extensions.DependencyInjection;
using Youxel.BaseServices;
using Youxel.DependencyInjection;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using Youxel.Helpers.HttpClientHelper.InternalHelper;

namespace Youxel
{
    public static class RegisterServices
    {
        public static void AddYouxelServices(this IServiceCollection serivces)
        {
            serivces.AddTransient(typeof(IServiceBaseParameter<,>), typeof(ServiceBaseParameter<,>));
            serivces.AddTransient<IInternalHttpClient, InternalHttpClient>();
            serivces.AddTransient<IExternalHttpClient, ExternalHttpClient>();
            serivces.DependencyRegisterByAssembly();

        }
    }
}
