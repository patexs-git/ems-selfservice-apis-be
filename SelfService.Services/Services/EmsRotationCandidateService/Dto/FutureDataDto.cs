using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class FutureDataDto
    {
        public Guid Id { get; set; }
        public List<dynamic> value { get; set; }
    }
}
