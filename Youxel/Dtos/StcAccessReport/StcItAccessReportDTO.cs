namespace Youxel.Dtos.StcAccessReport
{
    public class StcItAccessReportDTO 
    {
        public string RequestId { get; set; }
        public string PendingOn { get; set; }
        public string RequestedBy { get; set; }
        public string EmployeeNumber { get; set; }
        public string RequestDate { get; set; }
        public string Status { get; set; }
        public string ServiceTypeEn { get; set; }
        public string ServiceTypeAr { get; set; }
        public string ServiceProvided { get; set; }
        // from meta data
        public string scuServiceId { get; set; }
        public string StcReferenceNumber { get; set; }
        public string DepartmentId { get; set; }
        public string StcSystemName { get; set; }
        // from stc User
        public string UserGuid { get; set; }
        public string SystemUserName { get; set; }
        public string Reason { get; set; }
        //from employee info (submitted json)
        public string UserId { get; set; }
        public string PersonId { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string EmailAddress { get; set; }
        public string Position { get; set; }
        public string Costcenter { get; set; }
        public string Department { get; set; }
        public string SubDepartment { get; set; }
        public string Division { get; set; }
        public string Section { get; set; }
        public string Sctor { get; set; }
        public string Mobile { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string NationalIdentifier { get; set; }
        public string Organization { get; set; }
        public string Location { get; set; }
        public string StoreCode { get; set; }
        public string StoreName { get; set; }
        public string Job { get; set; }
        public string Nationality { get; set; }
        public string UserStatus { get; set; }
    }
}
