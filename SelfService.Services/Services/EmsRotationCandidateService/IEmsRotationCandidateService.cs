using SelfService.Entities.Entities;
using SelfService.Services.Services.EmsRotationCandidateService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmsRotationCandidateService
{
    public interface IEmsRotationCandidateService:ICrudService<EmsRotationCandidateDestination, EmsRotationCandidateDto, EmsRotationCandidateResponse>
    {
        Task<ServiceOutput> GetRotationProccessFilterAsync(string requestOrder);

        Task<ServiceOutput> GetAllCandidateListAsync(RotationCandidateListFilter model);

        Task<NewJobRotationRequest> PrepareFormForInitiate(Guid fileId,string requestorder);

        //Task<bool> UpdateCandidateListAsync(List<EmsRotationCandidateDto> data);
        Task<ServiceOutput> SaveFutureData(FutureDataDto data);
        Task<ServiceOutput> SaveCompensationData(CompensationDataDto data);
        Task<ServiceOutput> ExemptCandidates(List<string> data);
        Task<ServiceOutput> SendBackUpdateForCompensation(List<CompensationSendBackModel> data);

    }
}
