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
            public bool? IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Guid? RequestId { get; set; }


        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentSectorEn { get; set; }
        public string CurrentSectorAr { get; set; }
        public string CurrentGeneralDepartmentEn { get; set; }
        public string CurrentGeneralDepartmentAr { get; set; }
        public string CurrentDepartmentEn { get; set; }
        public string CurrentDepartmentAr { get; set; }
        public string CurrentDivisionEn { get; set; }
        public string CurrentDivisionAr { get; set; }
        public string CurrentSectionEn { get; set; }
        public string CurrentSectionAr { get; set; }
        public string CurrentUnitEn { get; set; }
        public string CurrentUnitAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; }  
        public string CurrentJobCode { get; set; }
        public string UpComingSectorEn { get; set; }
        public string UpComingSectorAr { get; set; }
        public string UpComingGeneralDepartmentEn { get; set; }
        public string UpComingGeneralDepartmentAr { get; set; }
        public string UpComingDepartmentEn { get; set; }
        public string UpComingDepartmentAr { get; set; }
        public string UpComingDivisionEn { get; set; }
        public string UpComingDivisionAr { get; set; }
        public string UpComingSectionEn { get; set; }
        public string UpComingSectionAr { get; set; }
        public string UpComingUnitEn { get; set; }
        public string UpComingUnitAr { get; set; }
        public string Justification { get; set; }
        public string RequesterManagerActionEn { get; set; }
        public string RequesterManagerActionAr { get; set; }
        public DateTime? RequesterManagerActionDate { get; set; }
        public string RequesterManagerNote { get; set; }
        public string FutureManagerActionEn { get; set; }
        public string FutureManagerActionAr { get; set; }
        public DateTime? FutureManagerActionDate { get; set; }
        public string FutureManagerNote { get; set; }
        public string SecondManagerActionEn { get; set; }
        public string SecondManagerActionAr { get; set; }
        public DateTime? SecondManagerActionDate { get; set; }
        public string SecondManagerNote { get; set; }
        public virtual RequestStatus Status { get; set; }
    }
}
