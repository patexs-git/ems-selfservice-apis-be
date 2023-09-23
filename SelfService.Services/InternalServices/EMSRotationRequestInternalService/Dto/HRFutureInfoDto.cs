using System;

namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto
{
    public class HRFutureInfoDto
    {
        public string EmployeeId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public string FutureManagerId { get; set; }
        public string FutureManagerAr { get; set; }
        public string FutureManagerEn { get; set; }
        public string ReasonOfChange { get; set; }
    }
}
