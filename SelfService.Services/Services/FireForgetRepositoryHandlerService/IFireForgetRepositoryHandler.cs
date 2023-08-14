using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.EMSRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.FireForgetRepositoryHandlerService
{
    public interface IFireForgetRepositoryHandler
    {
        void Execute(Func<IEMSMobilityFillVacancyCandidateRepository, IEMSRepository, Task> databaseWork);

    }
}
