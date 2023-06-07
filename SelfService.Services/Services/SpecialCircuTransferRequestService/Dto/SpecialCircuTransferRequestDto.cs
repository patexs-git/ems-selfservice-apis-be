using System;
using Youxel.Entities;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
   public class SpecialCircuTransferRequestDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string SPCircTransReqLevelConfigrationDetails { get; set; }
    }
}
