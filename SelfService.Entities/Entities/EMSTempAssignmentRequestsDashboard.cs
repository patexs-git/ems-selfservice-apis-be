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
        public string RequestOrder { get; set; }
        public DateTime? RequestDate { get; set; }
        public string PendingOnRoleEn { get; set; }
        public string PendingOnRoleAr { get; set; }
        public int statusId { get; set; }
        public string statusEn { get; set; }
        public string statusAr { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public bool? IsDeleted { get; set; }
        public int? EmployeeId { get; set; }    
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentDepartmentEn { get; set; }
        public string CurrentDepartmentAr { get; set; }
        public string CurrentSectionEn { get; set; }
        public string CurrentSectionAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; } // Job Id
        public string CurrentJobCode { get; set; }
        public string UpComingDepartmentEn { get; set; }
        public string UpComingDepartmentAr { get; set; }
        public string UpComingSectionEn { get; set; }
        public string UpComingSectionAr { get; set; }
        public DateTime? MovingFromDate { get; set; }
        public DateTime? MovingToDate { get; set; }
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
        public string UpComingLocationEn { get; set; }
        public string UpComingLocationAr { get; set; }
        public virtual RequestStatus Status { get; set; }
        public virtual Request Requests { get; set; }
    }
}