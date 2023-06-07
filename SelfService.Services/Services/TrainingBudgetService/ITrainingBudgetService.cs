using SelfService.Entities.Entities;
using SelfService.Services.Services.TrainingBudgetService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TrainingBudgetService
{
    public interface ITrainingBudgetService
    {
        Task<ServiceOutput> GetEmployeeTrainingBudget(string userId);
        Task<ServiceOutput> ValidateSubmitOfTrainingBudgetRequest(ValidateSubmitOfTrainingBudgetRequest validateSubmitOfTrainingBudgetRequest);
        Task<ServiceOutput> GetCourseList();
        Task<Guid> LinkEmployeeBudgetWithCourse(TR_CourseTrainingBudget tR_CourseTrainingBudget);
        Task<ServiceOutput> GetApprovedRequests(string userId);
        Task<ServiceOutput> UpdateEmployeeRequestAndBudget(UpdateEmployeeRequestBudget addCourseUpdateBudget);
        Task<bool> AddTripEstimatedPrice(string coutseTrainingBudgetId, string tripEstimatedPrice);
    }
}
