using AutoMapper;
using Microsoft.AspNetCore.Http;
using Youxel.EntityFramework;

namespace Youxel.BaseServices
{
    public interface IServiceBaseParameter<T,TKey> where T : class
    {
        IMapper Mapper { get; set; }
        IUnitOfWork UnitOfWork { get; set; }
        IHttpContextAccessor HttpContextAccessor { get; set; }
        IRepository<T , TKey> Repository { get; set; }
    }
}