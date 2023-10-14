using Microsoft.AspNetCore.Routing.Matching;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService
{
    public class EMSCandidateRotationDurationExtensionService : ServiceResponse, IEMSCandidateRotationDurationExtensionService
    {
        private readonly IEMSRotationProcessGridRepository _processGridRepository;
        public EMSCandidateRotationDurationExtensionService(IEMSRotationProcessGridRepository processGridRepository)
        {
            _processGridRepository = processGridRepository;
        }

        public async Task<ServiceOutput> RotationTenureEndingNotificationList()
        {
            // Get all employees that the tenureEndDate equals the dateTime.Now (today)
            var employees = await _processGridRepository.FindAllAsync(c => c.ExtensionNotificationDate != null && c.ExtensionNotificationDate.Value.Date == DateTime.Now.Date);

            if (employees == null)
                return GetResponse(null);

            // then we can get the manager of the employee
            var managers = employees.Select(x => new EMSCandidateRotationDurationExtensionResponse
            {
                EmployeeId = x.EmployeeId,
                EmployeeNameAr = x.EmployeeNameAr,
                EmployeeNameEn = x.EmployeeNameEn,
                ManagerId = x.ManagerId,
                ManagerNameAr = x.ManagerNameAr,
                ManagerNameEn = x.ManagerNameEn,
            });
            return GetResponse(managers);
        }

        public async Task<ServiceOutput> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest dto)
        {
            try
            {//need to add manager filter
                var employees = await _processGridRepository.FindPagedAsync(c => c.ExtensionNotificationDate != null && c.TenureEndDate != null &&
                    c.TenureEndDate.Value.Date >= DateTime.Now.Date && c.ExtensionNotificationDate.Value.Date <= DateTime.Now.Date,
                    skip: (int)dto.Skip,
                    take: (int)dto.Take == 0 ? 10 : (int)dto.Take);

                if (employees.Item2 == null)
                    return GetResponse(null);

                var result = employees.Item2.Select(x => new EMSCandidateRotationDurationExtensionGridResponse
                {
                    EmployeeId = x.EmployeeId,
                    EmployeeNameAr = x.EmployeeNameAr,
                    EmployeeNameEn = x.EmployeeNameEn,
                    JobCode = x.JobCode,
                    JobTitleAr = x.JobTitleAr,
                    JobTitleEn = x.JobTitleEn,
                    LocationId = x.LocationId,
                    LocationAr = x.LocationAr,
                    LocationEn = x.LocationEn,
                    TenureEndDate = x.TenureEndDate
                });
                return GetResponse(new { count = employees.Item1, tenureList = employees.Item2.ToList() });
            }
            catch (Exception ex)
            {
                throw new YouxelException(ex.Message);
            }

        }
    }
}
