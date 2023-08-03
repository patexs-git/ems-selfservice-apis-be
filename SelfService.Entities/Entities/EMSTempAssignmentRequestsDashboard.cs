using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSTempAssignmentRequestsDashboard : Entity
    {
        public Guid? RequestId { get; set; }
        public string RequestNo { get; set; }
        public DateTime? RequestDate { get; set; }
        public string PendingOnRoleEn { get; set; }
        public string PendingOnRoleAr { get; set; }
        public int statusId { get; set; }
        public string statusEn { get; set; }
        public string statusAr { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? EmployeeId { get; set; }    
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentDepartment { get; set; }
        public string CurrentSection { get; set; }
        public string CurrentLocation { get; set; }
        public string CurrentLineManager { get; set; } // Job Id
        public string CurrentJobCode { get; set; }
        public string UpComingDepartment { get; set; }
        public string UpComingSection { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Justification { get; set; }
        public DateTime? RequesterLastUpdateDate { get; set; }
        public string RequesterManagerActionEn { get; set; }
        public string RequesterManagerActionAr { get; set; }
        public DateTime? RequesterManagerActionDate { get; set; }
        public string RequesterManagerActionNote { get; set; }
        public string FutureManagerActionEn { get; set; }
        public string FutureManagerActionAr { get; set; }
        public DateTime? FutureManagerActionDate { get; set; }
        public string FutureManagerActionNote { get; set; }
        public string SecondManagerActionEn { get; set; }
        public string SecondManagerActionAr { get; set; }
        public DateTime? SecondManagerActionDate { get; set; }
        public string SecondManagerActionNote { get; set; }
        public string PortManagerActionEn { get; set; }
        public string PortManagerActionAr { get; set; }
        public DateTime? PortManagerActionDate { get; set; }
        public string PortManagerActionNote { get; set; }
        public string GradeEn { get; set; }
        public string GradeAr { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string JobTitle { get; set; }
        public string UpComingLocation { get; set; }
        public virtual RequestStatus Status { get; set; }
    }
}