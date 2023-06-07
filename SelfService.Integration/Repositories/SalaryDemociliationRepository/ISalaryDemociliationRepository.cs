using SelfService.Integration.Repositories.SalaryDemociliationRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.SalaryDemociliationRepository
{
    public interface ISalaryDemociliationRepository
    {
        Task< GetBankAccountListDto> getBankAccountList();
    }
}
