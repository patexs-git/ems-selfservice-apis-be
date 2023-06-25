using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService
{
    public interface ITemporaryAssignmentService
    {
        Task<bool> CheckCountOfWorkingDays(DateTime startDate, DateTime endDate);
        Task<bool> CheckOnEmpolyeeNumberOfTransfer(string empoyeeId);
        Task<ServiceOutput> SaveConfigrations(TemporaryAssignmentDTO model);
        Task<ServiceOutput> GetConfigrations();

    }
}
