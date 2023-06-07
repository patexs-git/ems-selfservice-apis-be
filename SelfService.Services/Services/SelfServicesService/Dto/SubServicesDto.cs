using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
  public class SubServicesDto
    {
        public ParentServiceDto ParentService { get; set; }
        public List<ServiceDto> SubServices { get; set; }
    }
}
