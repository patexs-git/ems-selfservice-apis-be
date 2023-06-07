using SelfService.Domain.DTO.Report;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IReportRepository : IRepository<Entities.Entities.Service>
    {
    }
}
