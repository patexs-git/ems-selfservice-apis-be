using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class GeneralConfigurationRepository : Repository<GeneralConfiguration>, IGeneralConfigurationRepository
    {
        private DbContext _context;
        public GeneralConfigurationRepository(DbContext context) : base(context)
        {
            _context = context; 
        }
    }
}
