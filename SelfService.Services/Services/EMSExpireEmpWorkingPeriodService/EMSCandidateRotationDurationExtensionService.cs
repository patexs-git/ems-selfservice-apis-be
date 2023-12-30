using AutoMapper;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Domain.Lookup.EMS;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using SelfService.Services.Services.UserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService
{
    public class EMSCandidateRotationDurationExtensionService : ServiceResponse, IEMSCandidateRotationDurationExtensionService
    {
        private readonly IEMSRotationProcessGridRepository _processGridRepository;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;
        private readonly IEMSRepository _emsRepository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;

        public EMSCandidateRotationDurationExtensionService(IEMSRotationProcessGridRepository processGridRepository, IUnitOfWork uow,
            IUserCacheService userCacheService, IEMSRepository emsRepository, IMapper mapper, ILogger<EMSCandidateRotationDurationExtensionService> logger)
        {
            _processGridRepository = processGridRepository;
            _uow = uow;
            _userCacheService = userCacheService;
            _emsRepository = emsRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceOutput> RotationTenureEndingNotificationList()
        {
            // Get all employees that the tenureEndDate equals the dateTime.Now (today)
            var employees = await _processGridRepository.FindAllAsync(c => c.ExtensionNotificationDate != null && c.ExtensionNotificationDate.Value.Date == DateTime.Now.Date);

            if (employees == null)
                return GetResponse(null);

            var Result = new EMSCandidateRotationDurationExtensionResponse()
            {
                TemplateCode = "EMSEmpExtensionCompileTenureEndingCurrManagerNotificationTemplate",
                Managers = employees.Select(x => new Managers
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
                    TenureEndDate = x.TenureEndDate.HasValue ? x.TenureEndDate.Value.Date.ToString("dd/MM/yyyy") : new DateTime().ToString("dd/MM/yyyy")
                }).ToList()
            };
            return GetResponse(Result);
        }

        public async Task<ServiceOutput> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest dto)
        {
            try
            {
                var loggedUser = await _userCacheService.RestoreUserFromCache(dto.UserWithDomain, dto.Language);
                if (loggedUser == null)
                {
                    throw new Exception("user is not found");
                }

                var employees = await _processGridRepository.FindPagedAsync(c => c.ExtensionNotificationDate != null && c.TenureEndDate != null &&
                    c.TenureEndDate.Value.Date >= DateTime.Now.Date && c.ExtensionNotificationDate.Value.Date <= DateTime.Now.Date && c.ManagerId == loggedUser.EmployeeId,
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
                    TenureEndDate = x.TenureEndDate.HasValue ? x.TenureEndDate.Value.Date.ToString("dd/MM/yyyy") : new DateTime().ToString("dd/MM/yyyy"),
                    IsExtended = x.IsExtended ?? null
                });
                return GetResponse(new { count = employees.Item1, tenureList = result.ToList() });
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
                    return GetResponse(false, "ERR_EMS_56");
                
                Employee.IsExtended = model.IsExtend;
                await _processGridRepository.UpdateAsync(Employee);

                var affectedRows = await _uow.CommitAsync();

                if (affectedRows <= 0)
                    return GetResponse(false, "ERR_EMS_56");

                try
                {
                    var body = new EMSSendTenureEndingMobilityTeamNotification
                    {
                        sendNotificationNewRq = new SendNotificationNewRq
                        {
                            Parameter = new Parameter
                            {
                                EmployeeId = Employee.EmployeeId,
                                EmployeeNameAr = Employee.EmployeeNameAr,
                                EmployeeNameEn = Employee.EmployeeNameEn,
                                JobCode = Employee.JobCode,
                                JobTitleAr = Employee.JobTitleAr,
                                JobTitleEn = Employee.JobTitleEn,
                                TenureEndDate = Employee.TenureEndDate.HasValue ? Employee.TenureEndDate.Value.Date.ToString("dd/MM/yyyy") : new DateTime().ToString("dd/MM/yyyy"),
                            }
                        }
                    };
                    await _emsRepository.EMSNotExtendRotation(body);
                }
                catch (Exception ex)
                {
                    var emsRunTimeObject = new EMSLoggerModel();
                    emsRunTimeObject.Model = model;
                    emsRunTimeObject.Exception = ex;

                    _logger.LogError("EMS Log Error Update Tenure Rotation Extension Stauts, BPM Integration " + JsonConvert.SerializeObject(emsRunTimeObject));
                    return GetResponse(null, "ERR_Internal_23", false);
                }
                return GetResponse(true, "Success");
            }
            catch (Exception ex)
            {
                return GetResponse(false, "ERR_EMS_56");
            }
        }

        public async Task<ServiceOutput> IsRotationExtensionRequestValid(RotationExtensionRequestValidationDto dto, string userEmail, Language languageCode)
        {
            var loggedUser = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (loggedUser == null)
            {
                throw new Exception("user is not found");
            }

            var rotationExtensionRequest = await _processGridRepository.FirstOrDefaultAsync(c => c.Id == dto.Id && c.EmployeeId == dto.EmployeeId &&
                    c.ManagerId == loggedUser.EmployeeId && c.IsExtended == null && c.ExtensionNotificationDate != null && c.TenureEndDate != null &&
                    c.TenureEndDate.Value.Date >= DateTime.Now.Date && c.ExtensionNotificationDate.Value.Date <= DateTime.Now.Date);

            return GetResponse(rotationExtensionRequest);
        }

    }
}
