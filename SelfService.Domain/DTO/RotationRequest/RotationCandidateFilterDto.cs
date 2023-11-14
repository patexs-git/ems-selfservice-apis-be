using System;

namespace SelfService.Domain.DTO.RotationRequest
{
    public class RotationCandidateFilterDto
    {
        public Guid RequestId { get; set; }
        public string EmployeeId { get; set; }
        public string SectorId { get; set; }
        public string CurrentLocationId { get; set; }
        public string NewLocationId { get; set; }
        public string JobCode { get; set; }
        public int Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
    }
}
