using SelfService.Services.Services.RequestServices.Dto;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class ServiceRequestStatusDto
    {
        public RequestStatusDto RequestStatus { get; set; }
        public int Count { get; set; }
        public float Percentage { get; set; }

    }
}