using Newtonsoft.Json;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class GetRotationCandidateDetatilsDto
    {
        public Guid Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string CategoryAr { get; set; }
        public string CategoryEn { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Image { get; set; }
        public string JobCode { get; set; }
        public string JobTitleAr { get; set; }
        public string JobTitleEn { get; set; }
        public string CurrentPositionCode { get; set; }
        public string CurrentPositionTitleAr { get; set; }
        public string CurrentPositionTitleEn { get; set; }
        public string FuturePositionCode { get; set; }
        public string FuturePositionTitleAr { get; set; }
        public string FuturePositionTitleEn { get; set; }
        public string Grade { get; set; }
        public string SectorAr { get; set; }
        public string SectorEn { get; set; }
        public string GeneralDepartmentAr { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string DepartmentAr { get; set; }
        public string DepartmentEn { get; set; }
        public string DevisionAr { get; set; }
        public string DevisionEn { get; set; }
        public string SectionAr { get; set; }
        public string SectionEn { get; set; }
        public string UnitAr { get; set; }
        public string UnitEn { get; set; }
        public string Experience { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string FurureLocationAr { get; set; }
        public string FutureLocationEn { get; set; }
        public float? MobilityScore { get; set; }
        public float? SpecialCaseScore { get; set; }
        public float? SeizureScore { get; set; }
        public float? TotalScore { get; set; }
        [JsonProperty("currentCompensation")]
        public CurrentEmployeeCompensationDto CurrentEmployeeCompensation { get; set; }
        [JsonProperty("autoCompensation")]
        public AutoFutureEmployeeCompensationDto AutoFutureEmployeeCompensation { get; set; }
        [JsonProperty("oldFutureCompensation")]
        public FutureEmployeeCompensationDto OldFutureEmployeeCompensation { get; set; }
        [JsonProperty("lastFutureCompensation")]
        public FutureEmployeeCompensationDto LastFutureEmployeeCompensation { get; set; }
        public bool? DidCompensationDirectorSendBack { get; set; }
        public string CompensationDirectorSendBackComment { get; set; }
    }
}
