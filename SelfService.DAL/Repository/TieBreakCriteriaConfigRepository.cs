using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Data;

namespace SelfService.DAL.Repository
{
    public class TieBreakCriteriaConfigRepository : Repository<TieBreakCriteriaConfigurations>, ITieBreakCriteriaConfigRepository
    {
        public TieBreakCriteriaConfigRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
