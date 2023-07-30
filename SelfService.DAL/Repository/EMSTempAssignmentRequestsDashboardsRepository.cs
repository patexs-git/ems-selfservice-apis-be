using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSTempAssignmentRequestsDashboardsRepository : Repository<EMSTempAssignmentRequestsDashboard>, IEMSTempAssignmentRequestsDashboardsRepository
    {
        public EMSTempAssignmentRequestsDashboardsRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
