using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class RequestActivityRepository : Repository<RequestActivity> , IRequestActivityRepository
    {
        private DbContext _context;
        public RequestActivityRepository(DbContext context) : base(context)
        {
            _context = context;
        }


    }
}
