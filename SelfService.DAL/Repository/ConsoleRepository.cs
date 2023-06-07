using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.DAL.DataContext;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace SelfService.DAL.Repository
{
    public class ConsoleRepository : Repository<ConsoleService>, IConsoleRepository
    {
        public ConsoleRepository(SelfServiceDbContext context, IConfiguration configuration, DbContext dbContext) :
       base(dbContext)
        {
        }


    }
}
