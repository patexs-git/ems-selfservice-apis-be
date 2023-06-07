
using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class ServiceMetaDataRepository : Repository<ServiceMetaDataKeys>, IServiceMetaDataRepository
    {
        private DbContext _context;
        public ServiceMetaDataRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
