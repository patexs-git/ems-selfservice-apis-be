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
    public class EMSMobilityFillVacancyRepository: Repository<EMSMobilityFillVacancy>, IEMSMobilityFillVacancyRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public EMSMobilityFillVacancyRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
