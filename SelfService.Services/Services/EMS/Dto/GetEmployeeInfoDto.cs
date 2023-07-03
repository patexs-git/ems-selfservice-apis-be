using Newtonsoft.Json;

namespace SelfService.Services.Services.EMS.Dto
{
    public class GetEmployeeInfoDto
    {
        public string LocationId { get; set; }
        public string Location { get; set; }
        public string SectorId { get; set; }
        public string Sector { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartment { get; set; }
        public string DepartmentId { get; set; }
        public string Department { get; set; }
        public string DivisionId { get; set; }
        public string Division { get; set; }
        public string SectionId { get; set; }
        public string Section { get; set; }
        public string UnitId { get; set; }
        public string Unit { get; set; }
        public string Category { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Grade { get; set; }
        public string HiringDate { get; set; }
        public string JobTitle { get; set; }
        public string LivingStatusId { get; set; }
        public string LivingStatus { get; set; }
        public string MaritalStatus { get; set; }
        public string PositionId { get; set; }
        public string LastYearPerformance { get; set; }
        public string YearBeforePerformance { get; set; }
        public string ManagerId { get; set; }
        public string JobCode { get; set; }
    }
}
