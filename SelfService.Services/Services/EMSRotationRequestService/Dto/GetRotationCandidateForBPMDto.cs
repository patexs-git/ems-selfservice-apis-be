using Newtonsoft.Json;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class GetRotationCandidateForBPMDto
    {
        [JsonProperty("request")]
        public BpmRotationRequest RotationRequest { get; set; }
        [JsonProperty("original")]
        public BpmRotationCandidateOriginal RotationCandidateOriginal { get; set; }
        [JsonProperty("destination")]
        public BpmRotationCandidateDestination RotationCandidateDestination { get; set; }
        [JsonProperty("compensation")]
        public AutoFutureEmployeeCompensationDto FutureCompensation { get; set; }
    }

    public class BpmRotationRequest
    {
        public DateTime EffectiveDate { get; set; }
    }

    public class BpmRotationCandidateOriginal
    {
        public string EmployeeId { get; set; }
        public string PositionCode { get; set; }
    }

    public class BpmRotationCandidateDestination
    {
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public string SectorId { get; set; }
        public string SectorAr { get; set; }
        public string SectorEn { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentAr { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentAr { get; set; }
        public string DepartmentEn { get; set; }
        public string DevisionId { get; set; }
        public string DevisionAr { get; set; }
        public string DevisionEn { get; set; }
        public string SectionId { get; set; }
        public string SectionAr { get; set; }
        public string SectionEn { get; set; }
        public string UnitId { get; set; }
        public string UnitAr { get; set; }
        public string UnitEn { get; set; }
        public string ManagerPositionCode { get; set; }
        public string ManagerPositionNameEn { get; set; }
        public string ManagerPositionNameAr { get; set; }
        public string CostCenterId { get; set; }
    }
}
