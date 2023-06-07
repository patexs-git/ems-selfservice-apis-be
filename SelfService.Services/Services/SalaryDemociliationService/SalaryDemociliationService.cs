using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using SelfService.Integration.Repositories.SalaryDemociliationRepository;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.UserServices;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using StatusParent = SelfService.Entities.Enum.StatusParent;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.SalaryDemociliationRequestService
{
    public class SalaryDemociliationRequestService : ServiceResponse, ISalaryDemociliationRequestService
    {
        #region Fields

        private readonly ISalaryDemociliationRepository _SalaryDemociliationRepository;
        
       


        #endregion Fields

        #region Constructors

        public SalaryDemociliationRequestService(ISalaryDemociliationRepository SalaryDemociliationRepository )
        {
            _SalaryDemociliationRepository = SalaryDemociliationRepository;
            
        }

        #endregion Constructors

        #region Public Methods

           
        public async Task<ServiceOutput> GetBankAccountList( )
        {
             var result = await _SalaryDemociliationRepository.getBankAccountList();
             return GetResponse(result);
        }
         
        #endregion Public Methods

     }
}