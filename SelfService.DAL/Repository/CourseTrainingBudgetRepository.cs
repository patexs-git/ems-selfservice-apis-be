using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using System;
using ServiceStack.Redis.Support.Queue.Implementation;
using System.Linq;
using System.Collections.Generic;
using Youxel.Entities;
using System.Globalization;

namespace SelfService.DAL.Repository
{
    public class CourseTrainingBudgetRepository : Repository<TR_CourseTrainingBudget>, ICourseTrainingBudgetRepository
    {
        private DbContext _context;
        public CourseTrainingBudgetRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Guid> AddNewCourseTrainingBudget(TR_CourseTrainingBudget tR_CourseTrainingBudget)
        {
            var result = await AddAsync(tR_CourseTrainingBudget);
            await _context.SaveChangesAsync();
            return result.Id;
        }

        public async Task<List<TR_CourseTrainingBudget>> GetApprovedRequests(string userId)
        {
            DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime endOfYear = new DateTime(DateTime.Now.Year, 12, 31);
            var dateAfter15Day = DateTime.Now.AddDays(15);
            var requestes = (await FindAllAsync(x => x.UserId.ToLower() == userId.ToLower() && x.Course.StartDate.Date >= dateAfter15Day.Date
            && x.CreatedAt.Date >= startOfYear.Date && x.CreatedAt.Date <= endOfYear.Date && x.Status == "Approved",
                include: src => src.Include(c => c.Course))).ToList();
            if (requestes != null || requestes.Count != 0)
                return requestes;
            return null;
        }

        public async Task<bool> UpdateRemainingBudget(float courseEstimatedPrice, string tripEstimatedPrice, string trainingBudgetId
            , string userId, string requestOrder, bool isCancle)
        {
            var entity = (await GetAsync(x => x.Id == new Guid(trainingBudgetId)
            && x.UserId.ToLower() == userId.ToLower() && x.RequestOrder.ToLower() == requestOrder.ToLower(),
            includes: src => src.TrainingBudget));
            if (entity != null)
            {
                if (isCancle)
                {
                    float consumedBudget = courseEstimatedPrice + entity.TripEstimatedPrice;
                    entity.Status = "Cancelled";
                    entity.TrainingBudget.ConsumeBudget -= consumedBudget;
                    entity.TrainingBudget.RemainingBudget += consumedBudget;
                    _context.Update(entity);
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    float consumedBudget = courseEstimatedPrice + entity.TripEstimatedPrice;
                    entity.Status = "Approved";
                    entity.TrainingBudget.ConsumeBudget += consumedBudget;
                    entity.TrainingBudget.RemainingBudget -= consumedBudget;
                    _context.Update(entity);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            else
                return false;
        }

        public async Task<bool> AddTripEstimatedPrice(string courseTrainingBudgetId, string tripEstimatedPrice)
        {
            var entity = (await GetAsync(x => x.Id == new Guid(courseTrainingBudgetId)));
            if (entity != null)
            {
                if (!string.IsNullOrEmpty(tripEstimatedPrice))
                {
                    entity.TripEstimatedPrice = float.Parse(tripEstimatedPrice);
                    _context.Update(entity);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            return true;
        }
    }
}