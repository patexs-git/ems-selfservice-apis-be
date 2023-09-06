using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationPlanPreparationRepository : Repository<EMSRotationPlanPreparation>, IEMSRotationPlanPreparationRepository
    {
        public EMSRotationPlanPreparationRepository(DbContext context) : base(context)
        {
        }
    }
}
