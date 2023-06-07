using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;


namespace SelfService.DAL.Repository
{
    public class FieldPortAllowanceConfigurationsRepository : Repository<FieldPortAllowanceConfigurations>, IFieldPortAllowanceConfigurationsRepository
    {
        private DbContext _context;
        public FieldPortAllowanceConfigurationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
