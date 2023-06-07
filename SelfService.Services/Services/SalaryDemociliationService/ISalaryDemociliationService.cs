using System.Threading.Tasks; 
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.SalaryDemociliationRequestService
{
    public interface ISalaryDemociliationRequestService
    {
        Task<ServiceOutput> GetBankAccountList( );
         
        
        }
}