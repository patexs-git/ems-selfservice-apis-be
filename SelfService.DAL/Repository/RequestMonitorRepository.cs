using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace SelfService.DAL.Repository
{
   public class RequestMonitorRepository : Repository<RequestsMonitor>, IRequestMonitorRepository
    {
        public RequestMonitorRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
