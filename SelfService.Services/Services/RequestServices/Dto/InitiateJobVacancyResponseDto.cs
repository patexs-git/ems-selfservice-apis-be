using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class InitiateJobVacancyResponseDto
    {
        public Guid RequestId { get; set; }
        public string RequestOrder { get; set; }
    }
}
