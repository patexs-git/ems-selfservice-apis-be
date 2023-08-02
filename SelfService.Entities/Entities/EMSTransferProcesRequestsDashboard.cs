using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSTransferProcesRequestsDashboard : Entity
    {
        public int StatusId { get; set; }
        public string GradeEn { get; set; }
        public string GradeAr { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string SourcePortId { get; set; }//location
        public string SourcePortEn { get; set; }
        public string SourcePortAr { get; set; }
        public string DestinsionPortId { get; set; }
        public string DestinsionPortEn { get; set; }
        public string DestinsionPortAr { get; set; }
        public bool? FinanicalImpact { get; set; }
        public string JobTitle { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Guid? RequestId { get; set; }


        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentSector { get; set; }
        public string CurrentGeneralDepartment { get; set; }
        public string CurrentDepartment { get; set; }
        public string CurrentDivision { get; set; }
        public string CurrentSection { get; set; }
        public string CurrentUnit { get; set; }
        public string CurrentLocation { get; set; }
        public string CurrentLineManager { get; set; }  
        public string CurrentJobCode { get; set; }
        public string UpComingSector { get; set; }
        public string UpComingGeneralDepartment { get; set; }
        public string UpComingDepartment { get; set; }
        public string UpComingDivision { get; set; }
        public string UpComingSection { get; set; }
        public string UpComingUnit { get; set; }
        public string Justification { get; set; }
        public string RequesterManagerAction { get; set; }
        public DateTime? RequesterManagerActionDate { get; set; }
        public string RequesterManagerNote { get; set; }
        public string FutureManagerAction { get; set; }
        public DateTime? FutureManagerActionDate { get; set; }
        public string FutureManagerNote { get; set; }
        public string SecondManagerAction { get; set; }
        public DateTime? SecondManagerActionDate { get; set; }
        public string SecondManagerNote { get; set; }
        public virtual RequestStatus Status { get; set; }
    }
}
