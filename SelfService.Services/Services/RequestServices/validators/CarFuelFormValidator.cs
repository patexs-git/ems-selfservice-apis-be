using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Integration.Dto;
using SelfService.Integration.Repositories.RequestsValidationIntegRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class CarFuelFormValidator : AbstractValidator<CarFuelFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> SubService = new List<string>() { "Extend balance", "Request fuel cards" };
        public CarFuelFormValidator(EmployeeInfoDto empInfo)
        {


            RuleFor(x => x.jobId).NotEmpty().NotNull().When(x => empInfo.EmployeeId != null).WithMessage("jobId is not correct");
            RuleFor(x => x.jobId).Must(x => x.ToLower().Equals(empInfo.EmployeeId.ToLower())).WithMessage("jobId is not correct");
            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empInfo.GivenName != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empInfo.GivenName?.ToLower())).WithMessage("employeeName is not correct");
            RuleFor(x => x.jobTitle).NotEmpty().NotNull().When(x => empInfo.JobTitle != null).WithMessage("jobTitle is not correct");
            RuleFor(x => x.jobTitle).Must(x => x.ToLower().Equals(empInfo.JobTitle?.ToLower())).WithMessage("jobTitle is not correct");
            RuleFor(x => x.location).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.name != null).WithMessage("location is not correct");
            RuleFor(x => x.location).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.name.ToLower())).WithMessage("location is not correct");
            RuleFor(x => x.department).NotNull().NotEmpty().When(x => empInfo.DepartmentName != null || empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empInfo.DepartmentName?.ToLower().TrimEnd()) || x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name?.ToLower().TrimEnd())).When(x => x.department != null).WithMessage("department is not correct");



            RuleFor(x => x.Justifications).NotEmpty().NotNull().WithMessage("Justifications is required");
            RuleFor(x => x.Justifications).Must(x=> x.Length<= 300).When(x=>x.Justifications != null).WithMessage("Justifications max length is 300 character");

            RuleFor(x => x.subService).NotEmpty().NotNull().WithMessage("subService is required");
            RuleFor(x => x.subService.key).NotEmpty().NotNull().When(x => x.subService != null).WithMessage("subService is required");
            RuleFor(x => x.subService.text).NotEmpty().NotNull().When(x => x.subService != null).WithMessage("subService is required");
            RuleFor(x => x.subService).Must(x => SubService.Any(a=>a == x.key )).When(x => x.subService != null).WithMessage("Invalid subService selection");


            RuleFor(x => x.startDate).NotEmpty().NotNull().When(x => x.subService != null && x.subService.key == "Extend balance").WithMessage("startDate is required");
            int number;
            RuleFor(x => x.amountForEach).NotEmpty().NotNull().When(x => x.subService != null && x.subService.key == "Extend balance").WithMessage("amountForEach is required");
            RuleFor(x => x.amountForEach).Must(x => x.Length <= 3).When(x => x.amountForEach != null && x.subService != null && x.subService.key == "Extend balance").WithMessage("amountForEach can be only 3 digits number");
            RuleFor(x => x.amountForEach).Must(x => int.TryParse(x, out number)).When(x => x.amountForEach != null && x.subService != null && x.subService.key == "Extend balance").WithMessage("amountForEach is not a valid number");

            RuleFor(x => x.amount).NotEmpty().NotNull().When(x =>  x.subService != null && x.subService.key == "Request fuel cards").WithMessage("amount is required");
            RuleFor(x => x.amount).Must(x=> x.Length<=5).When(x => x.amount != null && x.subService != null && x.subService.key == "Request fuel cards").WithMessage("amount can be only 5 digits number");
            RuleFor(x => x.amount).Must(x => int.TryParse(x, out number)).When(x => x.amount != null && x.subService != null && x.subService.key == "Request fuel cards").WithMessage("amount is not a valid number");

            RuleFor(x => x.attachments2).NotEmpty().NotNull().When(x => x.subService != null && x.subService.key == "Request fuel cards").WithMessage("attachments2 is required");
            RuleFor(x => x.attachments2)
                 .Must(x => x.value.Count <= 3).When(x => x.attachments2 != null)
                 .WithMessage("The number of attachments must not exceed 3.");
            RuleForEach(x => x.attachments2.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments2 != null)
                .WithMessage("Invalid attachment extensions.");
            RuleForEach(x => x.attachments2.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments2 != null)
            .WithMessage("Invalid attachment size.");

            RuleFor(x => x.attachments3).NotEmpty().NotNull().When(x => x.subService != null && x.subService.key == "Request fuel cards").WithMessage("attachments3 is required");
            RuleFor(x => x.attachments3)
                .Must(x => x.value.Count <= 3).When(x => x.attachments3 != null)
                .WithMessage("The number of attachments must not exceed 3.");
            RuleForEach(x => x.attachments3.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments3 != null)
                .WithMessage("Invalid attachment extensions.");
            RuleForEach(x => x.attachments3.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments3 != null)
            .WithMessage("Invalid attachment size.");

        }
    }
}
