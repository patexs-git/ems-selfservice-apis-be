using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SAPRepository.Dto
{
    public class SAPLookup
    {
        public string ArLabel { get; set; }
        public string EnLabel { get; set; }
        public string Id { get; set; }
    } 
    public class PurchaseLookup
    {
        public string Group { get; set; }
        public string Description { get; set; } 
    }
    public class vendorDto
    {
        public string Number { get; set; }
        public string Name { get; set; } 
    }
    public class approvalListDto
    {
        public string employeeName { get; set; }
        public string sequence { get; set; } 
        public string personnelNumber { get; set; } 
        public string approvalStatus { get; set; } 
    }
    public class PODetails 
    {
        public string RFP { get; set; }
        public string quantity { get; set; } 
        public string PRNumber { get; set; } 
        public string PONumber { get; set; } 
        public string createdOn { get; set; } 
        public string deliveryDate { get; set; }
        public string netValue { get; set; } 
        public vendorDto vendor { get; set; } 
        public List<approvalListDto> approvalList { get; set; }  
    }
    public class PODetailsDto 
    {
        public Header Header { get; set; }
        public PODetails Data { get; set; }
    }
    public class PRDetails
    {
        public string totalValue { get; set; }
        public List<PRDetail> purchaseRequisitions { get; set; }
    }
    public class PRDetail
    {
        public string number { get; set; }
        public string RFP { get; set; }
        public string documentType { get; set; }
        public string purchaseGroup { get; set; }
        public string shortText { get; set; }
        public string plant { get; set; }
        public string materialGroup { get; set; }
        public string unitOfMeasure { get; set; }
        public string valuationPrice { get; set; }
        public string emergencyReasonCode { get; set; }
        public string projectCode { get; set; }
        public string quantity { get; set; }
    }
    public class PRDetailsDto 
    {
        public Header Header { get; set; }
        public PRDetails Data { get; set; }
    }
    public class SAPLookupDto
    {
        public Header Header { get; set; }
        public List<SAPLookup> Data { get; set; }
    }
    public class PODetailDto
    {
        public Header Header { get; set; }
        public List<SAPLookup> Data { get; set; }
    }
    public class PurchaseLookupDto
    {
        public Header Header { get; set; }
        public List<PurchaseLookup> Data { get; set; }
    }
    public class Header
    {
        public string requestID { get; set; }
        public Status status { get; set; }
    }
    public class Status
    {
        public string code { get; set; }
        public string description { get; set; }
    }
}
