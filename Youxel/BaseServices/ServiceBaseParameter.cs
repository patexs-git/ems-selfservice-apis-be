using AutoMapper;
using Microsoft.AspNetCore.Http;
using Youxel.EntityFramework;

namespace Youxel.BaseServices
{
    public class ServiceBaseParameter<T,TKey> : IServiceBaseParameter<T,TKey> where T : class
    {

        public ServiceBaseParameter(
            IMapper mapper, 
            IUnitOfWork unitOfWork, 
            IHttpContextAccessor httpContextAccessor,
            IRepository<T,TKey> repository
            )
        {
            Mapper = mapper;
            UnitOfWork = unitOfWork;
            HttpContextAccessor = httpContextAccessor;
            Repository = repository;
        }

        public IMapper Mapper { get; set; }
        public IUnitOfWork UnitOfWork { get; set; }
        public IHttpContextAccessor HttpContextAccessor { get; set; }
        public IRepository<T , TKey> Repository { get; set; }
    }
}