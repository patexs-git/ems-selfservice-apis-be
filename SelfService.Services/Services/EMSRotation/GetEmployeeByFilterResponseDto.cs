using System;

namespace SelfService.Services.Services.EMSRotation
{
    public class GetEmployeeByFilterResponseDto
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string JobCode { get; set; }
        public string PositionName { get; set; }
        public string PayGrade { get; set; }
        public string PayscaleLevel { get; set; }
        public string PayGradeName { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string Company { get; set; }
        public string CompanyName { get; set; }
        public string SectorCode { get; set; }
        public string SectorName { get; set; }
        public string GeneralDepartmentCode { get; set; }
        public string GeneralDepartmentName { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Section { get; set; }
        public string Unit { get; set; }
        public DateTime? CompanyEntryDate { get; set; }
        public string City { get; set; }
        public string ZatcaExperince { get; set; }
        public string DepartmentName { get; set; }
        public string DivisionName { get; set; }
        public string SectionName { get; set; }
        public string UnitName { get; set; }
    }
}
