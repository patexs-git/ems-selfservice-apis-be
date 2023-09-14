using SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSScoreCriteriaConfigurationService
{
    public interface IEMSScoreCriteriaConfigurationService
    {
        Task<ServiceOutput> GetAllCriteria(CriteriaListFilter filter);
        Task<ServiceOutput> AddCriteria(AddEditCriteriaRequest Request);
        Task<ServiceOutput> EditCriteria(AddEditCriteriaRequest Request);
        Task<ServiceOutput> DeleteCriteria(Guid CriteriaId);
    }
}
