using System;
using Youxel.Entities;

namespace SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto
{
   public class AddRequestCheckTimesDto: IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid RequestId { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string CardNumber { get; set; }
    
    }
}
