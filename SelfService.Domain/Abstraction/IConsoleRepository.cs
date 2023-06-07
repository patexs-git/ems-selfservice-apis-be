
using System.Collections.Generic;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IConsoleRepository : IRepository<ConsoleService>
    {
       
    }
}
