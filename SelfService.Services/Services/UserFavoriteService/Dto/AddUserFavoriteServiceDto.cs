using System;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.Entities;

namespace SelfService.Services.Services.UserFavoriteService.Dto
{
    public class AddUserFavoriteServiceDto : IEntityDto<Guid?>
    {
        [SwaggerSchema("Service ID Is Required for update")]
        public Guid? Id { get; set; }
        public Guid ServiceId { get; set; }
        public bool IsFavorite { get; set; }

    }
}
