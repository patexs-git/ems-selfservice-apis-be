using RestSharp;
using SelfService.Integration.Repositories.IAMRepository.Dto;
using SelfService.Integration.Repositories.SAPRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.SavingDeductionLookupRepository
{
    public interface ISavingDeductionLookupRepository
    {
        Task<ServiceOutput> GetSavingBankRequestType(bool isArabic = true);
        Task<ServiceOutput> GetSavingBankRatioPercentage(bool isArabic = true);
        Task<ServiceOutput> GetSavingBankInvestment(bool isArabic = true);
        Task<ServiceOutput> GetSavingBankReasonForWithdraw(bool isArabic = true);

    }
}
