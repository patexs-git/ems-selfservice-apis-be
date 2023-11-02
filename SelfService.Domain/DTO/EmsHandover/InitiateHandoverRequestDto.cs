using System;

namespace SelfService.Domain.DTO.EmsHandover
{
    public class InitiateHandoverRequestDto
    {
        public string ParentRequestId { get; set; }
        public Employee Employee { get; set; }
        public FutureManager FutureManager { get; set; }
        public string NewLocationId { get; set; }
        public string NewLocationEn { get; set; }
        public string NewLocationAr { get; set; }
        public string NewSectorId { get; set; }
        public string NewSectorEn { get; set; }
        public string NewSectorAr { get; set; }
        public DateTime? JoiningDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool? ShowTakeHisFamilyWithHimCheckbox { get; set; }
    }

    public class Employee
    {
        public string Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string CategoryEn { get; set; }
        public string CategoryAr { get; set; }
        public DateTime? HiringDate { get; set; }
        public string LocationId { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentEn { get; set; }
        public string DepartmentAr { get; set; }
        public string MaritalStatusEn { get; set; }
        public string MaritalStatusAr { get; set; }
    }

    public class FutureManager
    {
        public string Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
    }
}
