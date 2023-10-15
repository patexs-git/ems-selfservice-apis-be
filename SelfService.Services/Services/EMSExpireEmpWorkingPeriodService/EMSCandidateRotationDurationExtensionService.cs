using Microsoft.AspNetCore.Routing.Matching;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using SelfService.Services.Services.UserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService
{
    public class EMSCandidateRotationDurationExtensionService : ServiceResponse, IEMSCandidateRotationDurationExtensionService
    {
        private readonly IEMSRotationProcessGridRepository _processGridRepository;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;

        public EMSCandidateRotationDurationExtensionService(IEMSRotationProcessGridRepository processGridRepository, IUnitOfWork uow,
            IUserCacheService userCacheService)
        {
            _processGridRepository = processGridRepository;
            _uow = uow;
            _userCacheService = userCacheService;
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
                JobCode = x.JobCode,
                JobTitleAr = x.JobTitleAr,
                JobTitleEn = x.JobTitleEn,
                TenureEndDate = x.TenureEndDate
            });
            return GetResponse(managers);
        }

        public async Task<ServiceOutput> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest dto)
        {
            try
            {

                var emp = await _userCacheService.RestoreUserFromCache(dto.UserWithDomain, dto.Language);

                var employees = await _processGridRepository.FindPagedAsync(c => c.ExtensionNotificationDate != null && c.TenureEndDate != null &&
                    c.TenureEndDate.Value.Date >= DateTime.Now.Date && c.ExtensionNotificationDate.Value.Date <= DateTime.Now.Date, //&&
                    //c.ManagerId = emp.EmployeeId, [[[manager filter]]]
                    skip: (int)dto.Skip,
                    take: (int)dto.Take == 0 ? 10 : (int)dto.Take);

                if (employees.Item2 == null)
                    return GetResponse(null);

                var result = employees.Item2.Select(x => new EMSCandidateRotationDurationExtensionGridResponse
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeNameAr = x.EmployeeNameAr,
                    EmployeeNameEn = x.EmployeeNameEn,
                    JobCode = x.JobCode,
                    JobTitleAr = x.JobTitleAr,
                    JobTitleEn = x.JobTitleEn,
                    LocationId = x.LocationId,
                    LocationAr = x.LocationAr,
                    LocationEn = x.LocationEn,
                    TenureEndDate = x.TenureEndDate,
                    IsExtended = x.IsExtended != null ? x.IsExtended.Value ? "Yes" : "No" : ""
                });
                return GetResponse(new { count = employees.Item1, tenureList = employees.Item2.ToList() });
            }
            catch (Exception ex)
            {
                throw new YouxelException(ex.Message);
            }

        }
        public async Task<ServiceOutput> UpdateTenureRotationExtensionStauts(EMSExtendRotationRequest model)
        {
            try
            {
                var Employee = await _processGridRepository.GetAsync(x => x.Id == model.Id);
                
                if (Employee is null)
                    GetResponse(false, "ERR_EMS_56");
                
                Employee.IsExtended = model.IsExtend;
                await _processGridRepository.UpdateAsync(Employee);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows > 0)
                return GetResponse(true, "Success");
            
            return GetResponse(false, "ERR_EMS_56");
        }
    }
}
