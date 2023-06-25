using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class TemporaryAssignmentConfigurationRepository : Repository<TemporaryAssignmentConfiguration>, ITemporaryAssignmentConfigurationRepository
    {
        private DbContext _context;
        public TemporaryAssignmentConfigurationRepository(DbContext context) : base(context)
        {
            _context = context;
        }

    }
}
