using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class GetHRFutureInfoDto
    {
        public Guid Id { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string Image { get; set; }
        public string DepartmentEn { get; set; }
        public string DepartmentAr { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public string FutureManagerId { get; set; }
        public string ReasonOfChange { get; set; }
    }
}
