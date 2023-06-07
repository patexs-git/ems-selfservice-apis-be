using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class ConsultationRepository : Repository<Consultation>, IConsultationRepository
    {
        private readonly DbContext _dbContext;
        public ConsultationRepository(DbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

    }
}
