using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Data;

namespace SelfService.DAL.Repository
{
    public class ScoringEngineConfigRepository : Repository<ScoringEngineConfigurations>, IScoringEngineConfigRepository
    {
        public ScoringEngineConfigRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
