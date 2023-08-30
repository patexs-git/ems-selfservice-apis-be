using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.EMSRepository;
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

        public void ExecuteEmployeeExemption(Func<IEmployeeExemptionRepository, IEMSRepository, IUnitOfWork, ILogger, Task> databaseWork)
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var employeeExemptionRepository = scope.ServiceProvider.GetRequiredService<IEmployeeExemptionRepository>();
                    var emsRepository = scope.ServiceProvider.GetRequiredService<IEMSRepository>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger>();
                    await databaseWork(employeeExemptionRepository, emsRepository, unitOfWork, logger);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
        }
    }
}
