using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
  public  class SmartMatchNotificationHistoryRepository : Repository<SmartMatchNotificationHistory>, ISmartMatchNotificationHistoryRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public SmartMatchNotificationHistoryRepository(SelfServiceDbContext selfServiceDbContext, DbContext context) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }
    }
}
