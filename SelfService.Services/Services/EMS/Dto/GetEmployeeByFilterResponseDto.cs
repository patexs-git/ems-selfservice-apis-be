using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.EMS.Dto
{
    public class GetEmployeeByFilterResponseDto
    {
        public string UserId { get; set; }
        public string FullNameAr { get; set; }
        public string FullNameEn { get; set; }
        public string FirstNameAr { get; set; }
        public string MiddleNameAr { get; set; }
        public string ThirdNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string MiddleNameEn { get; set; }
        public string ThirdNameEn { get; set; }
        public string LastNameEn { get; set; }
        public string Email { get; set; }
        public string PositionCode { get; set; }
        public string JobCode { get; set; }
        public string PositionTitleAr { get; set; }
        public string PositionTitleEn { get; set; }
        public string PayGrade { get; set; }
        public string PayscaleLevel { get; set; }
        public string PayGradeName { get; set; }
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public string Company { get; set; }
        public string CompanyName { get; set; }
        public string SectorId { get; set; }
        public string SectorName { get; set; }
        public string GeneralDepartmentId { get; set; }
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
