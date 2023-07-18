using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class MobilityEngineConfigurationRepository : Repository<EMSMobilityEngineConfiguration>, IMobilityEngineConfigurationRepository
    {
        private DbContext _context;
        public MobilityEngineConfigurationRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
