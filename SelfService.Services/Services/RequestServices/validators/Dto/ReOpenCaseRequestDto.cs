using SelfService.Domain.DTO;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Services.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class ReOpenCaseRequestDto
    {
        public List<string> name { get; set; }
        public List<string> department { get; set; }
        public DropDownDto taxType { get; set; }
        public DropDownDto typeOfRequest { get; set; }
        public List<string> tin { get; set; }
        public List<string> companyName { get; set; }
        public List<string> CaseID { get; set; }
        public List<string> DeclarationNumber { get; set; }
        public List<string> RETTReferenceNumber { get; set; }
        public List<string> TaxPeriod { get; set; }
        public List<string> ReasonToReopen { get; set; }
        public List<string> description { get; set; }
        public List<AttachmentDto> attachments { get; set; }
        public List<AttachmentDto> attachments2 { get; set; }
    }
}
