using SelfService.Domain.Abstraction;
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

        public IRRequestService(IUnitOfWork uow, IIRRepository repository)
        {
            _uow = uow;
            _repository = repository;
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var irRequest = await _repository.FirstOrDefaultAsync(x => x.Id == id);
            return GetResponse(irRequest);
        }
    }
}
