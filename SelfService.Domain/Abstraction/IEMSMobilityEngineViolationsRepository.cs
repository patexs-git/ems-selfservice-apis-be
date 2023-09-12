using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSMobilityEngineViolationsRepository : IRepository<Entities.Entities.EMSMobilityEngineViolations>
    {
        void DeleteBulk(List<EMSMobilityEngineViolations> model);

    }
}
