using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Domain.DTO.Service.ServiceAvailability
{
    public  class ServiceAvailabilityResponseDto
    {
        public bool Available { get; set; }
        public string Message { get; set; }
        public string Image { get; set; }
    }
}
