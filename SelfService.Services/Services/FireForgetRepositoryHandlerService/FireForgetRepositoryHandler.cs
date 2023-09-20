using Microsoft.Extensions.DependencyInjection;
using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService;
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

        public void ExecuteAddingRotationRequest(Func<IEMSRotationRequestInternalService, IBpmRepository, IRequestRepository, IUnitOfWork, Task> databaseWork)
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var emsRotationRequestInternalService = scope.ServiceProvider.GetRequiredService<IEMSRotationRequestInternalService>();
                    var bpmRepository = scope.ServiceProvider.GetRequiredService<IBpmRepository>();
                    var requestRepository = scope.ServiceProvider.GetRequiredService<IRequestRepository>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    await databaseWork(emsRotationRequestInternalService, bpmRepository, requestRepository, unitOfWork);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });

        }
    }
}
