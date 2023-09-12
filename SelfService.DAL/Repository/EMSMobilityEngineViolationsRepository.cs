using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSMobilityEngineViolationsRepository : Repository<EMSMobilityEngineViolations>, IEMSMobilityEngineViolationsRepository
    {
        private DbContext _context;
        public EMSMobilityEngineViolationsRepository(DbContext context) : base(context)
        {
            _context = context;
        }
        public void DeleteBulk(List<EMSMobilityEngineViolations> model)
        {
            _context.RemoveRange(model);

            _context.SaveChanges();
        }
    }
}
