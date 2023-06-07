using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
  public  class EmployeeProfileRepository : Repository<EmployeeProfile>, IEmployeeProfileRepository
    {
        private DbContext _context;
        public EmployeeProfileRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
