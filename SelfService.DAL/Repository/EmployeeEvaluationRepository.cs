using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
namespace SelfService.DAL.Repository
{
    public class EmployeeEvaluationRepository : Repository<EmployeeEvaluation>, IEmployeeEvaluationRepository
    {
        public EmployeeEvaluationRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}