using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.InternalServices.CompensationInternalService;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using System;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.FireForgetRepositoryHandlerService
{
    public interface IFireForgetRepositoryHandler
    {
        void Execute(Func<IEMSMobilityFillVacancyCandidateRepository, IEMSRepository, Task> databaseWork);
        void ExecuteAddingEmployeeExemptions(Func<IEmployeeExemptionRepository, IEMSRepository, IUnitOfWork, Task> databaseWork);
        void ExecuteRotationRequest(Func<IEMSRotationRequestInternalService, IRestSharpContainer, MicroServicesUrls, IBpmRepository, IUnitOfWork, IFileRepository,
                    IEMSRotationPlanPreparationRepository, IEMSRotationRequestRepository, IEMSRotationCandidateRepository,
                    IEMSRotationCandidateDestinationRepository, ISpecialCircuTransferRequestInternalServices, ITaskRepository,
                    IPendingOnRepository, IActionRepository, IEMSScoreCriteriaEmployeeConfigurationRepository, Task> databaseWork);
        void ExecuteGettingFutureEmployeeCompensation(Func<ICompensationInternalService, IEMSRepository, IK9ConfigurationsRepository, IHousingConfigurationsRepository,
                    IRelocationConfigurationsRepository, ITransportationConfigurationsRepository, IDistantLocationConfigurationsRepository, IFieldPortAllowanceConfigurationsRepository,
                    IEMSRotationCandidateDestinationRepository, IUnitOfWork, Task> databaseWork);
    }
}
