using SelfService.Domain.DTO;
using SelfService.Services.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class BuildingAccessCardDto
    {
        public DropDownDto accessType { get; set; }
        public DropDownDto requestType { get; set; }
        public DropDownDto issuanceReason { get; set; }
        public List<string> numberTimesLost { get; set; }
        public List<string> lossPlace { get; set; }
        public List<string> name3 { get; set; }
        public List<string> name4 { get; set; }
        public List<string> EmployeeId2 { get; set; }
        public List<string> nationalId { get; set; }
        public List<string> contractorName { get; set; }
        public List<string> contractorName2 { get; set; }
        public List<string> iqama { get; set; }
        public List<string> EmployeeId { get; set; }
        public DropDownDto nationality { get; set; }
        public DropDownDto gender { get; set; }
        public DropDownDto genderContractor { get; set; }
        public List<string> mobileNumber { get; set; }
        public List<string> contractingCompanyName { get; set; }
        public DropDownDto BusinessUnit { get; set; }
        public List<string> JobTitle3 { get; set; }
        public List<string> JobTitle1 { get; set; }
        public DropDownDto Location { get; set; }
        public DropDownDto SubLocation { get; set; }
        public List<AttachmentDto> attachments { get; set; }
        public List<string> officeTelephoneNumber { get; set; }
        public List<string> dateRangeContractor { get; set; }
        public List<string> dateRangeTrainee { get; set; }
        public List<string> cardExpiryDateContractor { get; set; }
        public List<string> cardExpiryDateTrainee { get; set; }
    }
}
