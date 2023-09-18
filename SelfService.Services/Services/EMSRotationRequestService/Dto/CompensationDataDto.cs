using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class CompensationDataDto
    {
        public Guid Id { get; set; }
        public List<dynamic> value { get; set; }
    }
}
