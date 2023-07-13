using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class AdminDashboardRequestList : Entity
    {
        //Employee Info
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string JobTitle { get; set; }
        public string EmployeeCategory { get; set; }
        public string Gender { get; set; }
        public string JobNumber { get; set; }
        public string ResidenceNumber { get; set; }
        public string ContractType { get; set; }
        public string JobDegree { get; set; }

        public string StartDate { get; set; }//hiring date
        public string CurrentLocationKey { get; set; }
        public string CurrentLocationName { get; set; }
        public string CurrentSectorKey { get; set; }
        public string CurrentSectorName { get; set; }
        public string CurrentDepartmentKey { get; set; }
        public string CurrentDepartmentName { get; set; }
        public string MaritalStatus { get; set; }

        //Transfer Data
        public string NewLocationKey { get; set; }
        public string NewLocationName { get; set; }
        public string NewSectorKey { get; set; }
        public string NewSectorName { get; set; }
        public string NewGeneralDepartmentKey { get; set; }
        public string NewGeneralDepartmentName { get; set; }
        public string NewDepartmentKey { get; set; }
        public string NewDepartmentName { get; set; }
        public string NewDivisionKey { get; set; }
        public string NewDivisionName { get; set; }
        public string NewSectionKey { get; set; }
        public string NewSectionName { get; set; }
        public string NewUnitKey { get; set; }
        public string NewUnitName { get; set; }
        public string SpecialCaseTypeKey { get; set; }
        public string SpecialCaseTypeName { get; set; }
        public string SpecialCaseCategoryKey { get; set; }
        public string SpecialCaseCategoryName { get; set; }
        public string CaseDescription { get; set; }
        public string Notes { get; set; }
        public bool IsLivingWithFamilyInCurrentLocation { get; set; }

        //IAudited
        public DateTime? CreatedDate { get; set; }
        public string CreatedByUserId { get; set; }
        public string CreatedByEmail { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public DateTime? ModifiedDate { get; set; }

        //others
        public string RequestOrder { get; set; }
        public string MedicalRiskStatusCode { get; set; }
        public string MedicalRiskStatusName { get; set; }
        public string RejectionReason { get; set; }
        public string VacantPositionId { get; set; }
        public string Score { get; set; }

        //Navigation
        public Guid RequestId { get; set; }
        public virtual Request Request { get; set; }

        public int? StatusId { get; set; }//not used yet
        public virtual RequestStatus Status { get; set; }

        public Guid? RequestPendingOnId { get; set; }//not used yet
        public virtual RequestPendingOn RequestPendingOn { get; set; }
    }
}
