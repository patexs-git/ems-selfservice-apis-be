using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.Domain.Abstraction
{
    public interface IEMSScoreCriteriaConfigurationRepository : IRepository<EMSScoreCriteriaConfiguration>
    {
        //void DeleteBulk(List<EMSScoreCriteriaConfiguration> model);

    }
}
