using System;

namespace SelfService.Services.Services.EmployeeExemptionService.Dto
{
    public class GetEmployeeExemptionDto
    {
        public Guid Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string JobCode { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public DateTime ExemptionEndDate { get; set; }
    }
}
