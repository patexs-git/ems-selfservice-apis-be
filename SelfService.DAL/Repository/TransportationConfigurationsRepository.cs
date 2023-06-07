using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class TransportationConfigurationsRepository : Repository<TransportationConfigurations>, ITransportationConfigurationsRepository
    {
        private DbContext _context;
        public TransportationConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }

    }
}
