
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService
{
    public class TemporaryAssignmentService : CrudService<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO, TemporaryAssignmentDTO>, ITemporaryAssignmentService
    {
        private readonly ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository;
        private readonly IRequestRepository requestRepository;
        public TemporaryAssignmentService(ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository, 
            IRequestRepository _requestRepository,
            IServiceBaseParameter<TemporaryAssignmentConfiguration, Guid?> parameters
            ) : base(parameters)

        {
            this.temporaryAssignmentConfigurationRepository = temporaryAssignmentConfigurationRepository;
            this.requestRepository = _requestRepository;
        }

        public async Task<bool> CheckCountOfWorkingDays(DateTime startDate, DateTime endDate)
        {
            //TODO INTEGRAT GET
            int numberOfWorkingDays = 5;
            var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x=>x.MaxWorkDayOfTransfer>0);
          //  int days = res.Select(x => x.MaxWorkDayOfTransfer).FirstOrDefault();
            if (res.MaxWorkDayOfTransfer >= numberOfWorkingDays)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> CheckOnEmpolyeeNumberOfTransfer(string empoyeeId)
        {
            var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x=>x.MaxNumberOfTransfer>0);
            //int Maxnumberofrequest = res.Select(x => x.MaxNumberOfTransfer).FirstOrDefault(); ;
            var allrequest = await requestRepository.GetAllAsync(x=>x.CreatedForEmpId==empoyeeId&&x.CreatedDate.Year.Equals(DateTime.Now.Year));
            int numberOfRequest = allrequest.Count();
            if (numberOfRequest <= res.MaxNumberOfTransfer)
            {
                return true;
            }
            return false;
        }

        public async Task<ServiceOutput> SaveConfigrations(TemporaryAssignmentDTO model)
        {
            if (model.MaxWorkDayOfTransfer <= 0)
            {
                return GetResponse(null, "ERR_EMS_CANNOT_ZERO", false);
            }
            if (model.MaxNumberOfTransfer <= 0)
            {
                return GetResponse(null, "ERR_EMS_CANNOT_ZERO", false);
            }
            var res = await UpdateAsync(model);
            if (res == null)
                return GetResponse(null, "ERR_EMS_51", false);

            return GetResponse(true, "SUCCESS_15");
        }

        public async Task<ServiceOutput> GetConfigrations ()
        {
            var result = await temporaryAssignmentConfigurationRepository.GetAllAsync();
            var existConfig = result.FirstOrDefault();

            var data = Mapper.Map<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO>(existConfig);
            return GetResponse(data);
        }

    }
}
