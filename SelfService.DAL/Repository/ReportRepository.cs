using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.Report;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class ReportRepository : Repository<Entities.Entities.Service> , IReportRepository
    {
        public ReportRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
