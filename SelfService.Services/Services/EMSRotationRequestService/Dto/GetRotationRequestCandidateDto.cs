using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class GetRotationRequestCandidateDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string JobCode { get; set; }
        public string JobTitleAr { get; set; }
        public string JobTitleEn { get; set; }
        public string CurrentPositionCode { get; set; }
        public string CurrentPositionTitleAr { get; set; }
        public string CurrentPositionTitleEn { get; set; }
        public string FuturePositionCode { get; set; }
        public string FuturePositionTitleAr { get; set; }
        public string FuturePositionTitleEn { get; set; }
        public string SectorId { get; set; }
        public string SectorAr { get; set; }
        public string SectorEn { get; set; }
        public string CurrentLocationId { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string FutureLocationId { get; set; }
        public string FutureLocationAr { get; set; }
        public string FutureLocationEn { get; set; }
        public bool IsPreferredLocation { get; set; }
        public string EffectiveDayAr { get; set; }
        public string EffectiveDayEn { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string FutureManagerId { get; set; }
        public string FutureManagerNameAr { get; set; }
        public string FutureManagerNameEn { get; set; }
        public float CurrentTotalSalary { get; set; }
        public float FutureTotalSalary { get; set; }
        public bool? DidCompensationDirectorSendBack { get; set; }
        public string CompensationDirectorSendBackComment { get; set; }
        public bool? IsExempt { get; set; }
    }
}
