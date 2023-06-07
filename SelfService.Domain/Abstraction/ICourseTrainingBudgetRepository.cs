using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface ICourseTrainingBudgetRepository : IRepository<TR_CourseTrainingBudget>
    {
        Task<Guid> AddNewCourseTrainingBudget(TR_CourseTrainingBudget tR_CourseTrainingBudget);
        Task<List<TR_CourseTrainingBudget>> GetApprovedRequests(string userId);
        Task<bool> UpdateRemainingBudget(float courseEstimatedPrice, string tripEstimatedPrice, string trainingBudgetId, string userId, string requestOrder, bool isCancle);
        Task<bool> AddTripEstimatedPrice(string courseTrainingBudgetId, string tripEstimatedPrice);
    }
}
