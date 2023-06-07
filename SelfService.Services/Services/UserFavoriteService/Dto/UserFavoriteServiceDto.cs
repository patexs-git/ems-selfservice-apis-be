using System;
using Youxel.Entities;

namespace SelfService.Services.Services.UserFavoriteService.Dto
{
    public class UserFavoriteServiceDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid ServiceId { get; set; }
        public bool IsFavorite { get; set; }
        
    }
}
