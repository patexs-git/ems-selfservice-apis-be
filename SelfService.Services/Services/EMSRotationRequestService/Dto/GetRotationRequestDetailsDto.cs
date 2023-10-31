using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    internal class GetRotationRequestDetailsDto
    {
        public DateTime EffectiveDate { get; set; }
        public string Description { get; set; }
        public string RequestTypeAr { get; set; }
        public string RequestTypeEn { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string RotationPeriodEn { get; set; }
        public string RotationPeriodAr { get; set; }
        public ulong NumberOfEmployees { get; set; }
        public List<string> Errors { get; set; }
    }
}
