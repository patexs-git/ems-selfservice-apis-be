using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class EmsRotationCandidateResponse:IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
    }
}
