using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Data;

namespace SelfService.Domain.Abstraction
{
    public interface IInterviewEvaluationTemplateRepository : IRepository<Entities.Entities.InterviewEvaluationTemplateConfigurations>
    {
    }
}
