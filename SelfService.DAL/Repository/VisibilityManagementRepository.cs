using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class VisibilityManagementRepository : EfBaseRepository<VisibilityManagement, long>,
        IVisibilityManagementRepository
    {
        public VisibilityManagementRepository(DbContext context) : base(context)
        {
            
        }
    }
}