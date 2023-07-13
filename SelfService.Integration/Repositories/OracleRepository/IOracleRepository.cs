using SelfService.Integration.Repositories.OracleRepository.Dtos.Response;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.OracleRepository
{
    public interface IOracleRepository
    {
        Task<bool> AddSpecialCircumstancesTransferRequest(AddSpecialCircumstancesTransferRequestDto dto);
        Task<bool> AdminDashboardUpdateRequest(AddSpecialCircumstancesTransferRequestDto dto);
        Task<OracleCommonResponse> ExecuteTaskAction(ExecuteTaskRequest dto);
        Task<OracleCommonResponse> UpdateSpecialCircumstancesTransferRequest(UpdateSpecialCircumstancesTransferRequestDto dto);
        Task<bool> UpdateSpecialCircumstancesTransferRequestStatus(UpdateSpecialCircumstancesTransferRequestStatusDto dto);
        Task<bool> UpdateMedicalRiskForSpecialCircumstancesTransferRequest(UpdateMedicalRiskForSpecialCircumstancesTransferRequestDto dto);
        Task<bool> UpdateScoreForSpecialCircumstancesTransferRequest(UpdateScoreForSpecialCircumstancesTransferRequestDto dto);
    }
}
