using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSScoreCriteriaEmployeeConfigurationRepository : IRepository<EMSScoreCriteriaEmployeeConfiguration>
    {
        void DeleteBulk(List<EMSScoreCriteriaEmployeeConfiguration> model);

    }
}
