using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using System;
using Youxel.Dtos;
using System.Linq;
using SelfService.Domain.DTO.Report;
using System.Collections.Generic;

namespace SelfService.DAL.Repository
{
    public class TrainingBudgetRepository : Repository<TR_Budget>, ITrainingBudgetRepository
    {
        private DbContext _context;
        public TrainingBudgetRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<TR_Budget> GetEmployeeTrainingBudget(string userId)
        {
            var entity = await GetAllAsync(x => x.UserID.ToLower() == userId.ToLower()
                    && x.StartDate.Date <= DateTime.Now.Date && x.EndDate.Date >= DateTime.Now.Date && x.IsActive
                    , v => v.Version, OrderingType.Descending);
            if (entity != null || entity.Count() != 0)
                return entity.FirstOrDefault();
            return null;
        }

        public async Task<List<TR_Budget>> GetAllTrainingBudget(TrainingBudgetRequestDto trainingBudgetRequestDto)
        {
            var entity = (await GetAllAsync(x=>x.CreatedDate.Date >= Convert.ToDateTime(trainingBudgetRequestDto.From).Date
            && x.CreatedDate.Date <= Convert.ToDateTime(trainingBudgetRequestDto.To).Date)).ToList();
            if (entity != null || entity.Count() != 0)
                return entity;
            return null;
        }
    }
}
