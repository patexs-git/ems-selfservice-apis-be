using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService
{
    public interface ITemporaryAssignmentInternalService
    {
        Task<bool> CheckCountOfWorkingDays(DateTime startDate, DateTime endDate);
        Task<bool> CheckOnEmpolyeeNumberOfTransfer(string empoyeeId);

    }
}
