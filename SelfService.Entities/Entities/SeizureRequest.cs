using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SeizureRequest : Entity
    {
        public Guid RequestId { get; set; }
        public string RequestOrder { get; set; }
        public Guid PendingOnId { get; set; } = Guid.Parse("CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D");
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifidDate { get; set; } = DateTime.Now;
        public string RequesterEmail { get; set; }
        public int status { get; set; }
        public string RequesterName { get; set; }
        public string HijriDate { get; set; }
        public DateTime Date { get; set; }
        public DateTime ReportDate { get; set; }
        public string MainViolationType { get; set; }
        public string MainViolationTypeText { get; set; }
        public string SecondaryViolationType { get; set; }
        public string SecondaryViolationTypeText { get; set; }
        public string SeizureCategory { get; set; }
        public string SeizureCategoryText { get; set; }
        public string ContainProhibitedItems { get; set; }
        public string ContainProhibitedItemsText { get; set; }
        public string SeizureReportNumber { get; set; }
        public string SeizureSpecialNumber { get; set; }
        public string PortName { get; set; }
        public string ReasonForSeizure { get; set; }
        public string TransportationMethod { get; set; }
        public string SeizureIncidentDescription { get; set; }
        public string SeizureReportType { get; set; }
        public decimal ViolationAmount { get; set; } = 0;
        public decimal SadadAmount { get; set; } = 0;
        public string SadadConfirmation { get; set; }
        public decimal CommercialFraudViolation { get; set; } = 0;
        public List<InsideOfficer> InsideOfficerTable { get; set; }
        public List<OutsideOfficer> OutsideOfficerTable { get; set; }
        public List<SeizureCategory> SeizureCategoryTable { get; set; }
        public RequestPendingOn PendingOn { get; set; }

        public string SellingInvoice { get; set; }
        public string ExternalOfficerInformation { get; set; }
        public string SadadConfirmationAttachment { get; set; }
        public string PositiveForensicChemicalReport { get; set; }
        public string SeizureRecordAttachments { get; set; }      
        public decimal PortReward { get; set; } = 0;
        public decimal CustomsFundReward { get; set; } = 0;
        public decimal TotalReward { get; set; } = 0;
        public decimal TotalUpdatedReward { get; set; } = 0;
        public string UpdatedRewardsNote { get; set; }
        public string BPMActiveTask { get; set; }
        public List<SeizureRequestHistory> ActionsHistory { get; set; }
    }
    public class SeizureRequestHistory : Entity
    { 
        public Guid RequestId { get; set; }
        public SeizureRequest Request { get; set; }
        public string userName { get; set; }
        public string Action { get; set; }
        public DateTime CreatedDate { get; set; }

    }
    public class OutsideOfficer : Entity
    {
        public Guid SeizureRequestId { get; set; }
        public SeizureRequest SeizureRequest { get; set; }
        public string ReporterName { get; set; }
        public string IqamaNumber { get; set; }
        public string RoleInSeizure { get; set; }
        public string IbanNumber { get; set; }
        public string PlaceOfWork { get; set; }
        public decimal Reward { get; set; } = 0;
    }

    public class SeizureCategory : Entity
    {
        public Guid SeizureRequestId { get; set; }
        public SeizureRequest SeizureRequest { get; set; }
        public string SeizureMainCategory { get; set; }
        public string SeizureSubCategory { get; set; }
        public string SeizureMainCategoryText { get; set; }
        public string SeizureSubCategoryText { get; set; }
        public decimal Quantity { get; set; } = 0;
        public string Unit { get; set; }
        public decimal SellingPrice { get; set; } = 0;
        public decimal Reward { get; set; } = 0;
        public decimal UpdatedReward { get; set; } = 0;
    }

    public class InsideOfficer : Entity
    {
        public Guid SeizureRequestId { get; set; }
        public SeizureRequest SeizureRequest { get; set; }
        public string EmployeeId { get; set; }
        public string UserName { get; set; }
        public string EmployeeName { get; set; }
        public string NationalID { get; set; }
        public string JobRole { get; set; }
        public string RoleInSeizure { get; set; }
        public string RoleInSeizureText { get; set; }
        public string Department { get; set; }
        public decimal Reward { get; set; } = 0;
    }

    public class SeizureUsersRoles : Entity
    {
        public string UserName { get; set; }
        public SeizureEmployeesRole SeizureRole { get; set; }
    }
    public enum SeizureEmployeesRole
    {
        TalentDevelopmentTeamLeader,
        TalentDevelopmentManager,
        FinancialAffairsAuditor,
        TalentDevelopmentReviewer,
        TalentDevelopmentAuditor
    }
}
