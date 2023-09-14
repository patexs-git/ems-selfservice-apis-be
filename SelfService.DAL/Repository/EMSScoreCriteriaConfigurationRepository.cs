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
    public class EMSScoreCriteriaConfigurationRepository : Repository<EMSScoreCriteriaConfiguration>, IEMSScoreCriteriaConfigurationRepository
    {
        private  readonly DbContext _context;
        public EMSScoreCriteriaConfigurationRepository(DbContext context) : base(context)
        {
            _context = context;
        }
       
    }
}
