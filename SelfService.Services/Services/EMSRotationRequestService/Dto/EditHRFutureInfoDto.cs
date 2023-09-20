using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class EditHRFutureInfoDto
    {
        public Guid Id { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public string FutureManagerId { get; set; }
        public string ReasonOfChange { get; set; }
    }
}
