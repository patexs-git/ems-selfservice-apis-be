using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Integration.Repositories.HousingRepository;
using SelfService.Integration.Repositories.HousingRepository.Dto;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.UserServices;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using StatusParent = SelfService.Entities.Enum.StatusParent;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.HousingRequestService
{
    public class HousingRequestService : ServiceResponse, IHousingRequestService
    {
        #region Fields

        private readonly IHousingRepository _HousingIntegrationRepository;
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly IRequestService _requestService;
        private readonly IFileRepository _fileRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly IDelegationsService _delegationsService;



        #endregion Fields

        #region Constructors

        public HousingRequestService(IHousingRepository HousingIntegrationRepository, IDelegationsService delegationsService,
            IUserCacheService userCacheService,
            IConfiguration configuration,
            IRequestService requestService,
            IFileRepository fileRepository, IIRequestRepository requestRepository)
        {
            _HousingIntegrationRepository = HousingIntegrationRepository;
            _userCacheService = userCacheService;
            _configuration = configuration;
            _requestService = requestService;
            _fileRepository = fileRepository;
            _requestRepository = requestRepository;
            _delegationsService = delegationsService;
        }

        #endregion Constructors

        #region Public Methods

        public async Task<ServiceOutput> GetHousingEmployeePerformanceEvaluationInformation(string employeeId, string userName)
        {
            if (userName.ToLower().Contains("diwandemoe")||userName.ToLower().Contains("diwandemoh"))
            {
                return GetResponse(true);

            }
            else
            {

                var employeeHousingUpdate = await _HousingIntegrationRepository.GetEmployeePerformanceEvaluationInformation(employeeId);

                var currentYear = DateTime.Now.Year;
                var lastYear = DateTime.Now.Year - 1;
                var latestYear = currentYear;

                if (employeeHousingUpdate == null)
                {
                    return GetResponse(false);
                }
                if (employeeHousingUpdate.Data.FirstOrDefault(a => a.startDate.Contains(currentYear.ToString())) == null)
                {
                    latestYear = lastYear;
                }
                var FinalData = employeeHousingUpdate.Data.Where(a => decimal.Parse(a.rating) >= 0 && a.startDate.Contains(latestYear.ToString())).ToList();

                if (FinalData.Count() == 0)
                {
                    return GetResponse(false);
                }
                if (FinalData.Where(a => decimal.Parse(a.rating) < 2).Count() > 0)
                {
                    return GetResponse(false);
                }
                else
                {
                    return GetResponse(true);
                }
            }

        }
        public async Task<ServiceOutput> GetEmployeePerformanceEvaluationInformation(string employeeId, string userName)
        {
            if (userName.ToLower().Contains("diwandemoa"))
            {
                return GetResponse(true);

            }
            else
            {

                var employeeHousingUpdate = await _HousingIntegrationRepository.GetEmployeePerformanceEvaluationInformation(employeeId);


                if (employeeHousingUpdate == null)
                {
                    return GetResponse(false);
                }

                var maxDate = employeeHousingUpdate.Data.OrderByDescending(i => Convert.ToDateTime(i.startDate)).FirstOrDefault()?.startDate;
                var LastestYear = Convert.ToDateTime(maxDate).Year;
                var FinalData = employeeHousingUpdate.Data.Where(a => decimal.Parse(a.rating) >= 0 && a.startDate.Contains(LastestYear.ToString())).ToList();

                if (FinalData.Count() == 0)
                {
                    return GetResponse(false);
                }
                if (FinalData.Where(a => decimal.Parse(a.rating) < 2).Count() > 0)
                {
                    return GetResponse(false);
                }
                else
                {
                    return GetResponse(true);
                }
            }

        }
        public async Task<ServiceOutput> GetEmployeeDisciplinarySanctionsInformation(string employeeId, string userName)
        {
            if (userName.ToLower().Contains("diwandemoe") || userName.ToLower().Contains("diwandemoh"))
            {
                return GetResponse(true);

            }
            else
            {
                var employeeHousingUpdate = await _HousingIntegrationRepository.GetEmployeeDisciplinarySanctionsInformation(employeeId);
                if (employeeHousingUpdate.Header.Status.Code != "E211001")
                {
                    var today = DateTime.Now.ToString("dd/MM/yyyy");
                    var todayDate = DateTime.ParseExact(today, "dd/MM/yyyy", null);
                    if (employeeHousingUpdate.Data?.Count > 0)
                    {
                        for (int i = 0; i < employeeHousingUpdate.Data.Count; i++)
                        {
                            var vDate = DateTime.ParseExact(employeeHousingUpdate.Data[i].violationDate, "dd/MM/yyyy", null);
                            if ((todayDate - vDate).Days < 180)
                                return GetResponse(false);
                        }
                    }
                    return GetResponse(true);
                }
                else
                    return GetResponse(true);
            }
        }
        public async Task<ServiceOutput> GetEmployeeEvaluations(string employeeId)
        {
            var result = await _HousingIntegrationRepository.GetEmployeePerformanceEvaluationInformation(employeeId);
            return GetResponse(result);
        }

        #endregion Public Methods

    }
}