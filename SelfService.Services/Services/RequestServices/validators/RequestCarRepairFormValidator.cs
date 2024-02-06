using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Integration.Dto;
using SelfService.Integration.Repositories.RequestsValidationIntegRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class RequestCarRepairFormValidator : AbstractValidator<RequestCarRepairFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> SubService = new List<string>() { "Periodic maintenance", "Maintenance" };
        public RequestCarRepairFormValidator(EmployeeInfoDto empInfo)
        {
            RuleFor(x => x.jobId).NotEmpty().NotNull().When(x => empInfo.EmployeeId != null).WithMessage("jobId is not correct");
            RuleFor(x => x.jobId).Must(x => x.ToLower().Equals(empInfo.EmployeeId?.ToLower())).WithMessage("jobId is not correct");
            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empInfo.GivenName != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empInfo.GivenName?.ToLower())).WithMessage("employeeName is not correct");
            RuleFor(x => x.jobTitle).NotEmpty().NotNull().When(x => empInfo.JobTitle != null).WithMessage("jobTitle is not correct");
            RuleFor(x => x.jobTitle).Must(x => x.ToLower().Equals(empInfo.JobTitle?.ToLower())).WithMessage("jobTitle is not correct");
            RuleFor(x => x.location).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.name != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.location).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.name.ToLower()))
                .WithMessage("location is not correct");
            RuleFor(x => x.department).NotNull().NotEmpty().When(x => empInfo.DepartmentName != null || empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department.name.ToLower().TrimEnd()) ||
            x.ToLower().TrimEnd().Equals(empInfo.DepartmentName.TrimEnd().ToLower())            
            ).WithMessage("department is not correct");


            RuleFor(x => x.subService).NotEmpty().NotNull().WithMessage("subService is required");
            RuleFor(x => x.subService.key).NotEmpty().NotNull().When(x => x.subService != null).WithMessage("subService is required");
            RuleFor(x => x.subService.text).NotEmpty().NotNull().When(x => x.subService != null).WithMessage("subService is required");
            RuleFor(x => x.subService).Must(x => SubService.Any(a=>a == x.key )).When(x => x.subService != null).WithMessage("Invalid subService selection");


            
            RuleFor(x => x.attachments).NotEmpty().NotNull().When(x => x.subService != null && x.subService.key == "Periodic maintenance").WithMessage("attachments is required");
            RuleFor(x => x.attachments)
                 .Must(x => x.value.Count <= 3).When(x => x.attachments != null)
                 .WithMessage("The number of attachments must not exceed 3.");
            RuleForEach(x => x.attachments.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");
            RuleForEach(x => x.attachments.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");

           
        }
    }
}
