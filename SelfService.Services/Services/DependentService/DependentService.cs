using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Extensions.Logging;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Services.Services.DependentService.Dto;
using SelfService.Integration.Repositories.DependentsIntegrationRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.DependentService
{
    public class DependentService : ServiceResponse, IDependentService
    {
        private readonly IDependentRepository _dependentRepository;
        private readonly IDependentsIntegrationRepository _dependentsIntegrationRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;

        public DependentService(IDependentRepository dependentRepository, IDependentsIntegrationRepository dependentsIntegrationRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<DependentService> logger)
        {
            _dependentRepository = dependentRepository;
            _dependentsIntegrationRepository = dependentsIntegrationRepository;
            _uow = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceOutput> GetDependents(string employeeId)
        {
            var respone = await _dependentsIntegrationRepository.GetDependants(employeeId);
            return GetResponse(respone?.getDependentData?.dependents);
        }

        public async Task<ServiceOutput> GetDependentList(RelatedPersonIdExternalListDto relatedPersonIdExternalList)
        {
            var respone = await _dependentRepository.GetDependentList(relatedPersonIdExternalList?.relatedPersonIdExternalList);
            return GetResponse(respone);
        }

        public async Task<ServiceOutput> AddNewDependent(DependentDto dto)
        {
            var request = _mapper.Map<Dependent>(dto);
            var respone = await _dependentRepository.AddNewDependent(request);
            return GetResponse(respone);
        }

        public async Task<ServiceOutput> UpdateDependent(DependentDto dto)
        {
            var request = _mapper.Map<Dependent>(dto);
            var respone = await _dependentRepository.UpdateDependent(request);
            return GetResponse(respone);
        }

        public async Task<ServiceOutput> DeleteDependent(DependentDto dto)
        {
            var request = _mapper.Map<Dependent>(dto);
            var respone = await _dependentRepository.DeleteDependent(request);
            return GetResponse(respone);
        }
    }
}
