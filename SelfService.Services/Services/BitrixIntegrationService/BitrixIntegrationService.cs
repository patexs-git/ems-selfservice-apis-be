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
using SelfService.Integration.Repositories.BitrixIntegrationRepository;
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

namespace SelfService.Services.Services.BitrixIntegrationService
{
    public class BitrixIntegrationService : ServiceResponse, IBitrixIntegrationService
    {
        #region Fields

        private readonly IBitrixIntegrationRepository _bitrixIntegrationRepository;
        private readonly IConfiguration _configuration;

        #endregion Fields

        #region Constructors

        public BitrixIntegrationService(IBitrixIntegrationRepository bitrixIntegrationRepository, IConfiguration configuration)
        {
            _bitrixIntegrationRepository = bitrixIntegrationRepository;
            _configuration = configuration;
        }

        #endregion Constructors

        #region Public Methods

        public async Task<ServiceOutput> GetTasksList(string userEmail, string Language, string start, string limit, string keyword)
        {
            var tasksList = await _bitrixIntegrationRepository.GetTasksList(userEmail, Language, start, limit, keyword);
            return GetResponse(tasksList);
        }
        public async Task<ServiceOutput> GetTaskDetails(string taskId, string Language)
        {
            var result = await _bitrixIntegrationRepository.GetTaskDetails(taskId, Language);
            return GetResponse(result);
        }

        #endregion Public Methods

    }
}