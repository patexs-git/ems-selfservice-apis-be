using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.FormPrint;
using SelfService.Integration.Repositories.TemplateRepository;
using SelfService.Integration.Repositories.TemplateRepository.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.PrintServicesService.ServiceFactory.ServiceImplementation
{
    public class NewEmployeeDirect : ServiceResponse, IService
    {
        private readonly ITemplateRepository _template;
        public NewEmployeeDirect(ITemplateRepository template)
        {
            _template = template;
        }
        public async Task<AttachmentResponseDto> ExportServiceRequestDetailsAsPdf(object serviceRequestPayload)
        {
            var newEmployeeDto = JsonConvert.DeserializeObject<NewEmployeeFormDto>(serviceRequestPayload.ToString());

            var parameters = new Dictionary<string, dynamic>
                {
                    {"employeeName", newEmployeeDto.EmployeeName ?? ""},
                    {"nationalityName", newEmployeeDto.Nationality ?? ""},
                    {"businessUnitName", newEmployeeDto.BsuinessUnit},
                    {"employeeId", newEmployeeDto.PersonId ?? ""},
                    {"divisionName", newEmployeeDto.Division ?? ""},
                    {"positionName",newEmployeeDto.PositionName ?? ""},
                    {"departmentName",newEmployeeDto.Department ?? ""},
                    {"JoiningDate", newEmployeeDto.JoiningDate ?? ""},
                    {"sectionName", newEmployeeDto.Section ?? ""},
                    {"nationalId", newEmployeeDto.IdIqama ?? ""},
                    {"directManager", newEmployeeDto.DirectManager ?? ""},
                    {"workingStartDate", newEmployeeDto.WorkStartingDate ?? ""},
                    {"note", newEmployeeDto.Note ?? ""},
                };
            var pdfPayload = new TemplateGenerateDto
            {
                Parameters = parameters,
                TemplateCode = "Service_StartWorkingConfitamtion"
            };
            var pdfAsBase64 = await _template.GetTemplateAsBase64(pdfPayload, Language.En);
            return new AttachmentResponseDto { Content = pdfAsBase64, FileName = "NewEmployeeForm.pdf" };

        }

        public async Task<AttachmentResponseDto> ExportCertificateOfEmployeeAsPdf(object serviceRequestPayload)
        {
            var newEmployeeDto = JsonConvert.DeserializeObject<CertificateOfEmployeePdfDto>(serviceRequestPayload.ToString());

            var parameters = new Dictionary<string, dynamic>
                {
                    {"Employee_Name_Ar", newEmployeeDto.EmployeeNameAr ?? ""},
                    {"Employee_Name", newEmployeeDto.EmployeeNameEn ?? ""},
                    {"Employee_ID", newEmployeeDto.NationalId ?? ""},
                    {"Position_Name", newEmployeeDto.position},
                    {"startDate", newEmployeeDto.EmployeeStartDate ?? ""},
                    {"endDate", newEmployeeDto.TerminationDate ?? ""},

                };
            var pdfPayload = new TemplateGenerateDto
            {
                Parameters = parameters,
                TemplateCode = "TEMPLATE_PDF_CERTIFICATE_OFFICIAL_EMPLOYEE"
            };
            var pdfAsBase64 = await _template.GetTemplateAsBase64(pdfPayload, Language.En);
            return new AttachmentResponseDto { Content = pdfAsBase64, FileName = "CertificateOfEmploymentForm.pdf" };

        }

        public async Task<AttachmentResponseDto> ExportCertificateOfKafaatTrianeeAsPdf(object serviceRequestPayload)
        {
            var newEmployeeDto = JsonConvert.DeserializeObject<KafaatTrianeDto>(serviceRequestPayload.ToString());

            var parameters = new Dictionary<string, dynamic>
                {
                    {"Employee_Name_Ar", newEmployeeDto.EmployeeNameAr ?? ""},
                    {"Employee_Name", newEmployeeDto.EmployeeNameEn ?? ""},
                    {"Employee_ID", newEmployeeDto.NationalId ?? ""},
                
                    {"startDate", newEmployeeDto.EmployeeStartDate ?? ""},
                    {"endDate", newEmployeeDto.TerminationDate ?? ""},

                };
            var pdfPayload = new TemplateGenerateDto
            {
                Parameters = parameters,
                TemplateCode = "TEMPLATE_PDF_CERTIFICATE_KAFAAT_TRAINEE"
            };
            var pdfAsBase64 = await _template.GetTemplateAsBase64(pdfPayload, Language.En);
            return new AttachmentResponseDto { Content = pdfAsBase64, FileName = "CertificateOfKafaatTrineePdfForm.pdf" };

        }

       

        public async Task<AttachmentResponseDto> ExportjobinterviewServiceRequestDetailsAsPdf(object serviceRequestPayload)
        {
            var newEmployeeDto = JsonConvert.DeserializeObject<NewAutomatingJobInterviewsForm>(serviceRequestPayload.ToString());

            var parameters = new Dictionary<string, dynamic>
                {
                    {"candidateName", newEmployeeDto.CandidateName ?? ""},
                    {"idIqamaNumber", newEmployeeDto.IdIqamaNumber ?? ""},
                    {"qualificationLevel", newEmployeeDto.QualificationLevel},
                    {"major", newEmployeeDto.Major ?? ""},
                    {"gpa", newEmployeeDto.GPA ?? ""},
                    {"university",newEmployeeDto.University ?? ""},
                    {"currentEmployer",newEmployeeDto.CurrentEmployer ?? ""},
                    {"yearsOfExperience", newEmployeeDto.YearsOfExperience ?? ""},
                    {"noticePeriod", newEmployeeDto.NoticePeriod ?? ""},
                    {"currentSalary", newEmployeeDto.CurrentSalary ?? ""},
                    {"resumeSource", newEmployeeDto.ResumeSource ?? ""},
                    {"position", newEmployeeDto.Position ?? ""},
                   // {"level", newEmployeeDto.Level ?? ""},
                    {"department", newEmployeeDto.Department ?? ""},
                    {"interview", newEmployeeDto.Interview ?? ""},
                     {"level", newEmployeeDto.Level ?? ""},
                    {"AcceptedForHiring", newEmployeeDto.AcceptedForHiring ?? ""},
                    {"RelativesInZATCADrobdown", newEmployeeDto.RelativesInZATCADrobdown ?? ""},
                    {"RelativesInZATCARemark", newEmployeeDto.RelativesInZATCARemark ?? ""},
                   
                };
            for(int i = 0; i < 4; i++)
            {
                if (i < newEmployeeDto.Approvels.Count())
                {
                    parameters.Add("memberEmail" + i , newEmployeeDto.Approvels[i].MemberEmail);
                    parameters.Add("memberName" + i , newEmployeeDto.Approvels[i].MemberName);
                    parameters.Add("isChairman" + i , newEmployeeDto.Approvels[i].isChairman);
                    parameters.Add("chairmanType" + i , newEmployeeDto.Approvels[i].ChairmanType);
                }
                else
                {
                    parameters.Add("memberEmail" + i, "");
                    parameters.Add("memberName" + i , "");
                    parameters.Add("isChairman" + i , "");
                    parameters.Add("chairmanType" + i , "");
                }
            }
            var pdfPayload = new TemplateGenerateDto
            {
                Parameters = parameters,
                TemplateCode = "Service_AutomatingJobInterviews"
            };
            var pdfAsBase64 = await _template.GetTemplateAsBase64(pdfPayload, Language.En);
            return new AttachmentResponseDto { Content = pdfAsBase64, FileName = "NewAutomatingJobInterviewsForm.pdf" };

        }


    }
}
