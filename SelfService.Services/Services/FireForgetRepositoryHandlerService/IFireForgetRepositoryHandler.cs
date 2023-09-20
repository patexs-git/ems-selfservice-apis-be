using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService;
using System;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.FireForgetRepositoryHandlerService
{
    public interface IFireForgetRepositoryHandler
    {
        void Execute(Func<IEMSMobilityFillVacancyCandidateRepository, IEMSRepository, Task> databaseWork);
        void ExecuteAddingEmployeeExemptions(Func<IEmployeeExemptionRepository, IEMSRepository, IUnitOfWork, Task> databaseWork);
        void ExecuteAddingRotationRequest(Func<IEMSRotationRequestInternalService, IBpmRepository, IRequestRepository, IUnitOfWork, Task> databaseWork);
    }
}
