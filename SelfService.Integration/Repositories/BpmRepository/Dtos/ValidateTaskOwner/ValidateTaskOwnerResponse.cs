using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner
{
    public class ValidateTaskOwnerResponse 
    {
        public bool IsOwner { get; set; }
        public string status { get; set; }
        public string errorMessage { get; set; }
    }
}
