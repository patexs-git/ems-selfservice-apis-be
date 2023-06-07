using System;
namespace SelfService.Services.Services.SelfServicesService.Dto
{
  public  class GetServiceEditFormOutput
    {
        public object RequestForm { get; set; }
        public string ServiceName { get; set; }
        public Guid ServiceId { get; set; }
    }
}
