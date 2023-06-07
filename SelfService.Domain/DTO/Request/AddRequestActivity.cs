using System;
using Youxel.Dtos;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Domain.DTO.Request
{
    public class AddRequestActivityDto
    {
        public AddRequestActivityDto()
        {
            CacheEmployeeDto = new CacheEmployeeDto();
        }
        public Guid RequestId { get; set; }
        public RequestActivityType RequestActivityType { get; set; }
        public Guid RequestActivityTypeId { get; set; }
        public string UserEmail { get; set; }
        public string ActivityTextAr { get; set; }
        public string ActivityTextEn { get; set; }
        public CacheEmployeeDto CacheEmployeeDto { get; set; }
    }

}
