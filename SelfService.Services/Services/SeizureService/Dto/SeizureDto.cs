using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.SeizureService.Dto
{
    public class SiezureFilterDto
    {
        public string RequestId { get; set; }
        public string SeizureReport { get; set; }
        public string MainCategory  { get; set; }
        public string Port  { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int TotalReward { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Status { get; set; }
        public Guid? PendingOn { get; set; }
    }
  
    public class MonthlySiezureApproveDDL
    {
        public int Year { get; set; }
        public int MonthNo { get; set; }
        public string Month { get; set; }
    }
    public class MonthlySiezureDto
    {
        public int Year { get; set; }
        public string Month { get; set; }
        public int MonthNo { get; set; }
        public int Status { get; set; }
        public int RequestsCount { get; set; }
        public int OfficersCount { get; set; }
        public int SeizuresCount { get; set; }
        public decimal TotalReward { get; set; }
        public decimal TotalUpdatedReward { get; set; }
    }
    public class SiezuresOfficersResultDto
    {
        public int OfficersCount { get; set; }
        public string RoleInSeizure { get; set; }
    }
    public class ApprovedSiezuresDto
    {
        public int CommercialFrauds { get; set; }
        public int ForbiddenViolations { get; set; }
        public List<string> TasksList { get; set; }
        public List<SiezuresOfficersResultDto> Officers { get; set; }
        public decimal ToltalRewards { get; set; }
    }
    
    public class SiezurePagedDto
    {

        public Guid RequestId { get; set; }
        public string RequestOrder { get; set; }
        public Guid PendingOnId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifidDate { get; set; } = DateTime.Now;
        public string RequesterEmail { get; set; }
        public int status { get; set; }
        public string RequesterName { get; set; }
        public string HijriDate { get; set; }
        public DateTime Date { get; set; }
        public DateTime ReportDate { get; set; }
        public string MainViolationType { get; set; }
        public string SecondaryViolationType { get; set; }
        public string SeizureCategory { get; set; }
        public string ContainProhibitedItems { get; set; }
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
        public List<InsideOfficerDto> InsideOfficerTable { get; set; }
        public List<OutsideOfficerDto> OutsideOfficerTable { get; set; }
        public List<SeizureCategoryDto> SeizureCategoryTable { get; set; }
        public RequestPendingOn PendingOn { get; set; }
        public List<AttachmentDto> SellingInvoice { get; set; }
        public List<AttachmentDto> ExternalOfficerInformation { get; set; }
        public List<AttachmentDto> SadadConfirmationAttachment { get; set; }
        public List<AttachmentDto> PositiveForensicChemicalReport { get; set; }
        public List<AttachmentDto> SeizureRecordAttachments { get; set; }
        public decimal PortReward { get; set; } = 0;
        public decimal CustomsFundReward { get; set; } = 0;
        public decimal TotalReward { get; set; } = 0;
        public decimal TotalUpdatedReward { get; set; } = 0;
    }
    public class OutsideOfficerDto
    {
        public Guid SeizureRequestId { get; set; }
        public string ReporterName { get; set; }
        public string IqamaNumber { get; set; }
        public string RoleInSeizure { get; set; }
        public string IbanNumber { get; set; }
        public string PlaceOfWork { get; set; }
        public decimal Reward { get; set; } = 0;
    }

    public class SeizureCategoryDto
    {
        public Guid SeizureRequestId { get; set; }
        public string SeizureMainCategory { get; set; }
        public string SeizureSubCategory { get; set; }
        public decimal Quantity { get; set; } = 0;
        public string Unit { get; set; }
        public decimal SellingPrice { get; set; } = 0;
        public decimal Reward { get; set; } = 0;
        public decimal UpdatedReward { get; set; } = 0;
    }

    public class InsideOfficerDto
    {
        public Guid SeizureRequestId { get; set; }
        public string EmployeeId { get; set; }
        public string UserName { get; set; }
        public string EmployeeName { get; set; }
        public string NationalID { get; set; }
        public string JobRole { get; set; }
        public string RoleInSeizure { get; set; }
        public string Department { get; set; }
        public decimal Reward { get; set; } = 0;
    }

    public class CheckSeizureEmployeeRoleResponseDto
    {
        public bool IsAllowed { get; set; }
        public SeizureEmployeesRole Role { get; set; }
    }
   
    public enum Actions
    {
        REJECT,
        ACCEPT,
        SENTBACK
    }

}
