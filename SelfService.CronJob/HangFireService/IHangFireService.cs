using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.CronJob.HangFireService
{
   public interface IHangFireService
    {
        //void AddOrUpdateJobVacancies();
        //void AddOrUpdateEmployeeProfile();
        //void AddOrUpdateMatchEmployeeForJobVacanct();
        void ExecuteActionJobVacancies();
    }
}
