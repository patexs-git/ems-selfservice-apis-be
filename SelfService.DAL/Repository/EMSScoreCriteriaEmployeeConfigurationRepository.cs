using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSScoreCriteriaEmployeeConfigurationRepository : Repository<EMSScoreCriteriaEmployeeConfiguration>, IEMSScoreCriteriaEmployeeConfigurationRepository
    {
        private  readonly DbContext _context;
        public EMSScoreCriteriaEmployeeConfigurationRepository(DbContext context) : base(context)
        {
            _context = context;
        }
        public void DeleteBulk(List<EMSScoreCriteriaEmployeeConfiguration> model)
        {
            _context.RemoveRange(model);

            _context.SaveChanges();
        }
    }
}
