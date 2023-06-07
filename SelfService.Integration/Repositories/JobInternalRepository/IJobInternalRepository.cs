using SelfService.Integration.Repositories.JobInternalRepository.DTOS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.JobInternalRepository
{
    public interface IJobInternalRepository
    {
        Task<List<JobVacancyResponse>> GetJobVacancies();

    }
}
