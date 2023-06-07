using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SalaryDemociliationRepository.Dto
{ 

    public class GetBankAccountListDto
    {
        public banksListsOutputDto banksListsOutput { get; set; }
        
    }
    public class banksListsOutputDto
    {
        public responseBodyDto responseBody { get; set; }
        
    }
   
    public class responseBodyDto
    {
        public sfBanksListResultDto sfBanksListResult { get; set; }
        
    }
    public class sfBanksListResultDto
    {
        public List<Result> results { get; set; }
        
    }
   

    public class Result
    { 
        public string routingNumber { get; set; }
        public string externalCode { get; set; }
        public string businessIdentifierCode { get; set; }
        public string bankName { get; set; }
        public string bankCountry { get; set; } 
    }
}
