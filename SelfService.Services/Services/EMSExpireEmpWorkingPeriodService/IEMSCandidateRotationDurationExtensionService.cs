using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService
{
    public interface IEMSCandidateRotationDurationExtensionService
    {
        Task<ServiceOutput> RotationTenureEndingNotificationList();
        Task<ServiceOutput> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest dto);
        Task<ServiceOutput> UpdateTenureRotationExtensionStauts(EMSExtendRotationRequest model);
    }
}
