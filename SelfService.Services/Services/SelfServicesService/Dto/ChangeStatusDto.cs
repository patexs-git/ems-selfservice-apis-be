using System;
using System.Collections.Generic;
using System.Text;
using ServiceStack.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
  public  class ChangeStatusDto
    {
        [Required]
        [SwaggerSchema("Service ID")]
        public Guid? Id { get; set; }
        [SwaggerSchema("Service Status")] public bool IsActive { get; set; }
    }
}
