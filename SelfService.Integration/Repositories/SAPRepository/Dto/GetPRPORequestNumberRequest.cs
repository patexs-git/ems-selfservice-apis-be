using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SAPRepository.Dto
{
    public class GetPRPORequestNumberRequest
    {
       public string RequestOrderType { get; set; }
       public string PRPONumber { get; set; }
    }
}
