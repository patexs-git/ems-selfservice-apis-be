using System;

namespace SelfService.Domain.DTO
{
    public class InitiateJobApplicationRequestDtoRoot : InitiateRequestDtoRoot
    {
        public Guid JobVacancyRequestId { get; set; }
    }
}