using AutoMapper;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.Base
{
    public class BaseService
    {
        protected readonly IUnitOfWork Uow;
        protected readonly IMapper Mapper;
        public BaseService(IUnitOfWork uow, IMapper mapper)
        {
            Uow = uow;
            Mapper = mapper;
        }
    }
}
