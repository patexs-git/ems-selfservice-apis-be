using SelfService.Services.Services.RequestServices.validators.Dto;
using SelfService.Services.Services.SeizureService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class SeizureRequestDto
    {
        public string RequesterEmail { get; set; }
        public string RequesterName { get; set; }
        public string HijriDate { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ReportDate { get; set; }
        public DropDownDto MainViolationType { get; set; }
        public DropDownDto SecondaryViolationType { get; set; }
        public DropDownDto SeizureCategory { get; set; }
        public DropDownDto ContainProhibitedItems { get; set; }
        public string SeizureReportNumber { get; set; }
        public string PortName { get; set; }    
        public string ReasonForSeizure { get; set; }
        public string TransportationMethod { get; set; }
        public string SeizureIncidentDescription { get; set; }
        public string SeizureReportType { get; set; }
        public decimal? ViolationAmount { get; set; }
        public decimal? SadadAmount { get; set; }
        public string SadadConfirmation { get; set; }
        public decimal? CommercialFraudViolation { get; set; }
        public List<InsideOfficerTable> InsideOfficerTable { get; set; }
        public List<OutsideOfficerTable> OutsideOfficerTable { get; set; }
        public List<SeizureCategoryTable> SeizureCategoryTable { get; set; }
        public Attachments SellingInvoice { get; set; }
        public Attachments SeizureRecordAttachments { get; set; }
        public Attachments ExternalOfficerInformation { get; set; }
        public Attachments SadadConfirmationAttachment { get; set; }
        public Attachments PositiveForensicChemicalReport { get; set; }
    }
    public class OutsideOfficerTable
    {
        public string ReporterName { get; set; }
        public string IqamaNumber { get; set; }
        public string RoleInSeizure { get; set; }
        public string IbanNumber { get; set; }
        public DropDownDto PlaceOfWork { get; set; }
    }

    public class SeizureCategoryTable
    {
        public DropDownDto SeizureMainCategory { get; set; }
        public DropDownDto SeizureSubCategory { get; set; }
        public decimal? Quantity { get; set; }
        public DropDownDto Unit { get; set; }
        public decimal? SellingPrice { get; set; }
    }

    public class InsideOfficerTable
    {
        public string EmployeeId { get; set; }
        public string UserName { get; set; }
        public string EmployeeName { get; set; }
        public string NationalID { get; set; }
        public string JobRole { get; set; }
        public DropDownDto RoleInSeizure { get; set; }
        public string Department { get; set; }
    }
}
