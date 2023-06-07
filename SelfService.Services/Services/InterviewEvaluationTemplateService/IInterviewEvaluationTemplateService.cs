using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
 using System;
 using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InterviewEvaluationTemplateService
{
    public interface IInterviewEvaluationTemplateService : ICrudService<InterviewEvaluationTemplateConfigurations, EditInterviewEvaluationTemplateDto, InterviewEvaluationTemplateDto>
    {
        Task<ServiceOutput> EditInterviewEvaluationTemplateConfig(EditInterviewEvaluationTemplateDto model);
        Task<ServiceOutput> GetAllInterviewEvaluationTemplateConfig();
    }
}
