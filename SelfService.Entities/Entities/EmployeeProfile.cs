using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class EmployeeProfile : Entity, IAudited
    {
        public string EmployeeCode{ get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public DateTime HiringDate { get; set; }
        public string Competency { get; set; }
        public string JobfamilyCode { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public string Educations { get; set; }
        public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string GeneralDepartmentCode { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DevisionCode { get; set; }
        public string DevisionEN { get; set; }
        public string DevisionAR { get; set; }
        public string SectionCode { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string UnitCode { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string PreviousPositionAR { get; set; }
        public string PreviousPositionEN { get; set; }
        public string PreviousSectorAR { get; set; }
        public string PreviousSectorEN { get; set; }
        public string PreviousLocationAR { get; set; }
        public string PreviousLocationEN { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public virtual ICollection<EmployeesJobVacancies> EmployeesJobVacancies { get; set; } = new Collection<EmployeesJobVacancies>();
        public string PayGradeCode { get; set; }
        public string PayGradeAr { get; set; }
        public string PayGradeEn { get; set; }
        public string Major { get; set; }
        public string Qualification { get; set; }
        public string LocationCode { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string Certificate { get; set; }
        public int? GenderCode { get; set; }
        public string GenderEn { get; set; }
        public string GenderAr { get; set; }
        public string NationalityCode { get; set; }
        public string NationalityEn { get; set; }
        public string NationalityAr { get; set; }
        public string Phone { get; set; }
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new Collection<JobApplication>();
        public virtual ICollection<SmartMatchDailyNotification> SmartMatchDailyNotification { get; set; } = new Collection<SmartMatchDailyNotification>();
        public virtual ICollection<SmartMatchNotificationHistory> SmartMatchNotificationHistory { get; set; } = new Collection<SmartMatchNotificationHistory>();
        public string ManagerCode { get; set; }
        public string ManagerEmail { get; set; }
        public string PositionCode { get; set; }
        public DateTime PositionStartDate { get; set; }
        public string PositionNameAr { get; set; }
        public string PositionNameEn { get; set; }
        public decimal TotalYearsOfExperience { get; set; }

    }
}
