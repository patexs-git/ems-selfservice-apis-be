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
        public int? JobfamilyId { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
        public int? SectorId { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public int? GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public int? DevisionId { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public int? SectionId { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public int? UnitId { get; set; }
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
        public string JobCode { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string JobGrade { get; set; }
        public string Major { get; set; }
        public string Qualification { get; set; }
        public string LocationId { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string Certificate { get; set; }
        public string GenderEn { get; set; }
        public string GenderAr { get; set; }
        public string NationalityId { get; set; }
        public string NationalityEn { get; set; }
        public string NationalityAr { get; set; }
        public string Phone { get; set; }
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new Collection<JobApplication>();
        public virtual ICollection<SmartMatchDailyNotification> SmartMatchDailyNotification { get; set; } = new Collection<SmartMatchDailyNotification>();
        public virtual ICollection<SmartMatchNotificationHistory> SmartMatchNotificationHistory { get; set; } = new Collection<SmartMatchNotificationHistory>();

    }
}
