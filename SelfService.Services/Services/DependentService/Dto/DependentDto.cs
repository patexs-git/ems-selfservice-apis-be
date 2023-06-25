using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.DependentService.Dto
{
    public class DependentDto
    {
        public string RelatedPersonIdExternal { get; set; }
        public string needMedicalInsurance { get; set; }
        public string activationDate { get; set; }
    }
}
