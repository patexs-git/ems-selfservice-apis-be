using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSTransferProcessDashboardRepositoy : Repository<EMSTransferProcesRequestsDashboard>, IEMSTransferProcessDashboardRepositoy
    {
        public EMSTransferProcessDashboardRepositoy(DbContext dbContext) : base(dbContext) { }
    }
}
