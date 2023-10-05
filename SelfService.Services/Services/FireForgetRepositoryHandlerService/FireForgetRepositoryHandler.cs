using Microsoft.Extensions.DependencyInjection;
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
    public class FireForgetRepositoryHandler : IFireForgetRepositoryHandler
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public FireForgetRepositoryHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public void Execute(Func<IEMSMobilityFillVacancyCandidateRepository, IEMSRepository, Task> databaseWork)
        {
            // Fire off the task, but don't await the result
            Task.Run(async () =>
            {
                // Exceptions must be caught
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IEMSMobilityFillVacancyCandidateRepository>();
                    var intgRepositiry = scope.ServiceProvider.GetRequiredService<IEMSRepository>();
                    await databaseWork(repository, intgRepositiry);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
        }

        public void ExecuteAddingEmployeeExemptions(Func<IEmployeeExemptionRepository, IEMSRepository, IUnitOfWork, Task> databaseWork)
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var employeeExemptionRepository = scope.ServiceProvider.GetRequiredService<IEmployeeExemptionRepository>();
                    var emsRepository = scope.ServiceProvider.GetRequiredService<IEMSRepository>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    await databaseWork(employeeExemptionRepository, emsRepository, unitOfWork);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
        }

        public void ExecuteRotationRequest(Func<IEMSRotationRequestInternalService, IRestSharpContainer, MicroServicesUrls, IBpmRepository, IUnitOfWork, IFileRepository,
            IEMSRotationPlanPreparationRepository, IEMSRotationRequestRepository, IEMSRotationCandidateRepository, IEMSRotationCandidateDestinationRepository,
            ISpecialCircuTransferRequestInternalServices, ITaskRepository, IPendingOnRepository, IActionRepository, IEMSScoreCriteriaEmployeeConfigurationRepository, Task> databaseWork)
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var emsRotationRequestInternalService = scope.ServiceProvider.GetRequiredService<IEMSRotationRequestInternalService>();
                    //var requestRepository = scope.ServiceProvider.GetRequiredService<IRequestRepository>();
                    var restSharpContainer = scope.ServiceProvider.GetRequiredService<IRestSharpContainer>();
                    var microServicesUrls = scope.ServiceProvider.GetRequiredService<MicroServicesUrls>();
                    var bpmRepository = scope.ServiceProvider.GetRequiredService<IBpmRepository>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var fileRepository = scope.ServiceProvider.GetRequiredService<IFileRepository>();
                    var emsRotationPlanPreparationRepository = scope.ServiceProvider.GetRequiredService<IEMSRotationPlanPreparationRepository>();
                    var emsRotationRequestRepository = scope.ServiceProvider.GetRequiredService<IEMSRotationRequestRepository>();
                    var emsRotationCandidateRepository = scope.ServiceProvider.GetRequiredService<IEMSRotationCandidateRepository>();
                    var emsRotationCandidateDestinationRepository = scope.ServiceProvider.GetRequiredService<IEMSRotationCandidateDestinationRepository>();
                    var specialCircuTransferRequestInternalServices = scope.ServiceProvider.GetRequiredService<ISpecialCircuTransferRequestInternalServices>();
                    var taskRepository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
                    var pendingOnRepository = scope.ServiceProvider.GetRequiredService<IPendingOnRepository>();
                    var actionRepository = scope.ServiceProvider.GetRequiredService<IActionRepository>();
                    var emsScoreCriteriaEmployeeConfigurationRepository = scope.ServiceProvider.GetRequiredService<IEMSScoreCriteriaEmployeeConfigurationRepository>();

                    await databaseWork(emsRotationRequestInternalService, restSharpContainer, microServicesUrls, bpmRepository, unitOfWork, fileRepository, emsRotationPlanPreparationRepository,
                        emsRotationRequestRepository, emsRotationCandidateRepository, emsRotationCandidateDestinationRepository, specialCircuTransferRequestInternalServices, taskRepository,
                        pendingOnRepository, actionRepository, emsScoreCriteriaEmployeeConfigurationRepository);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });

        }

        public void ExecuteGettingFutureEmployeeCompensation(Func<ICompensationInternalService, IEMSRepository, IK9ConfigurationsRepository, IHousingConfigurationsRepository,
            IRelocationConfigurationsRepository, ITransportationConfigurationsRepository, IDistantLocationConfigurationsRepository, IFieldPortAllowanceConfigurationsRepository,
            IEMSRotationCandidateDestinationRepository, IUnitOfWork, Task> databaseWork)
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var compensationInternalService = scope.ServiceProvider.GetRequiredService<ICompensationInternalService>();
                    var emsRepository = scope.ServiceProvider.GetRequiredService<IEMSRepository>();
                    var k9ConfigurationsRepository = scope.ServiceProvider.GetRequiredService<IK9ConfigurationsRepository>();
                    var housingConfigurationsRepository = scope.ServiceProvider.GetRequiredService<IHousingConfigurationsRepository>();
                    var relocationConfigurationsRepository = scope.ServiceProvider.GetRequiredService<IRelocationConfigurationsRepository>();
                    var transportationConfigurationsRepository = scope.ServiceProvider.GetRequiredService<ITransportationConfigurationsRepository>();
                    var distantLocationConfigurationsRepository = scope.ServiceProvider.GetRequiredService<IDistantLocationConfigurationsRepository>();
                    var fieldPortAllowanceConfigurationsRepository = scope.ServiceProvider.GetRequiredService<IFieldPortAllowanceConfigurationsRepository>();
                    var emsRotationCandidateDestinationRepository = scope.ServiceProvider.GetRequiredService<IEMSRotationCandidateDestinationRepository>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    await databaseWork(compensationInternalService, emsRepository, k9ConfigurationsRepository, housingConfigurationsRepository, relocationConfigurationsRepository,
                        transportationConfigurationsRepository, distantLocationConfigurationsRepository, fieldPortAllowanceConfigurationsRepository, emsRotationCandidateDestinationRepository, unitOfWork);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
        }
    }
}
