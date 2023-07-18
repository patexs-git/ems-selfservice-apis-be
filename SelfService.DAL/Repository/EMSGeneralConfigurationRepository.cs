using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSGeneralConfigurationRepository : Repository<EMSGeneralConfiguration>, IEMSGeneralConfigurationRepository
    {
        private DbContext _context;
        public EMSGeneralConfigurationRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
