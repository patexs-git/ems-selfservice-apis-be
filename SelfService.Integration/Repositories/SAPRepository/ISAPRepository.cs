using SelfService.Integration.Repositories.IAMRepository.Dto;
using SelfService.Integration.Repositories.SAPRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.SAPRepository
{
    public interface ISAPRepository
    {
        Task<ServiceOutput> GetRFPMaterial();
        Task<ServiceOutput> GetRFPDocumentTypes();
        Task<ServiceOutput> GetRFPUnitMeasures();
        Task<ServiceOutput> GetRFPPurchase();
        Task<ServiceOutput> SetRfpPrNumber(PrNumebrInitiate dto);
        Task<ServiceOutput> SubmitRFPPurchaseRequest(CreatePRDto dto);
        Task<ServiceOutput> GetPurchaseOrderDetails(string Id);
        Task<ServiceOutput> GetPurchaseRequestDetails(string Id);
        Task<ServiceOutput> GetRfpRequestNumber(string prNumber);
        Task<ServiceOutput> GetPRPORequestNumber(GetPRPORequestNumberRequest getPRPORequestNumber);

    }
}
