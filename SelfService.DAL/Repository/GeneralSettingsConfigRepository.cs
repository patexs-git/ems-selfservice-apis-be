using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Data;

namespace SelfService.DAL.Repository
{
    public class GeneralSettingsConfigRepository : Repository<GeneralSettingsConfigurations>, IGeneralSettingsConfigRepository
    {
        public GeneralSettingsConfigRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
