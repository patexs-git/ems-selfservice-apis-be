using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Enum.EMS
{
    public enum TransferProcessRoleLevelEnum
    {
        CurrentManager =0,
        SecondManager = 1,
        ODTeam =2,
        ODDirector = 3,
        HRBusinessPartner = 4,
        DirectorHRBP =5,
        FutureManager_GMFutureBU =6,
        CompensationTeam =7,
        CompensationDirector = 8,
        DeputyGovernorCurrentSector = 9,
        Deputy_ViceGovernorFutureSector = 10,
        Deputy_GovernorHC = 11,
        Governor = 12
    }
}
