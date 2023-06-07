using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class InterviewEvaluationTemplateRepository : Repository<InterviewEvaluationTemplateConfigurations>, IInterviewEvaluationTemplateRepository
    {
        public InterviewEvaluationTemplateRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
