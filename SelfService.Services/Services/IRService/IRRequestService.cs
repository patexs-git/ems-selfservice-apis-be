using DocumentFormat.OpenXml.Office2010.Excel;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.IRService
{
    public class IRRequestService : ServiceResponse, IIRRequestService
    {
        private readonly IUnitOfWork _uow;
        private readonly IIRRepository _repository;
        private readonly IBusinessOwnersBasedOnImpactedApps _businessOwnersBasedOnImpactedApps;

        public IRRequestService(IUnitOfWork uow, IIRRepository repository, IBusinessOwnersBasedOnImpactedApps businessOwnersBasedOnImpactedApps)
        {
            _uow = uow;
            _repository = repository;
            _businessOwnersBasedOnImpactedApps = businessOwnersBasedOnImpactedApps;
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var irRequest = await _repository.FirstOrDefaultAsync(x => x.Id == id);
            return GetResponse(irRequest);
        }

        public async Task<ServiceOutput> GetBusinessOwners()
        {
            var BOs = await _businessOwnersBasedOnImpactedApps.GetAllAsync();
            return GetResponse(BOs);
        }

    }
}
