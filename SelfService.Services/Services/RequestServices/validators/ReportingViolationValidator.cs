using FluentValidation;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class ReportingViolationValidator : AbstractValidator<ReportingViolationFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };

        public ReportingViolationValidator(EmployeeInfoDto empInfo)
        {
            var personalInfo = empInfo.UserProfileInfoErp.data.genericProfile.personalInfo.name;
            var personalInfoAr = empInfo.UserProfileInfoErp.data.genericProfile.personalInfo.nameArabic;
                
            RuleFor(x => x.email).NotNull().NotEmpty().When(x => empInfo.Mail != null && x.isShowMyData == true).WithMessage("User email is invalid");
            RuleFor(x => x.email).Equal(empInfo.Mail).When(x => x.isShowMyData == true).WithMessage("User email is invalid");
            RuleFor(x => x.employeeName).NotNull().NotEmpty().When(x => x.isShowMyData == true).WithMessage("User name is invalid");
            RuleFor(x => x.employeeName).Must(x => x.Equals(personalInfo.first + " " + personalInfo.middle + " " + personalInfo.last) ||
                x.Equals(personalInfoAr.first + " " + personalInfoAr.middle + " " + personalInfoAr.last)).When(x => x.isShowMyData == true && x.employeeName != null)
                .When(x=> x.employeeName != null).WithMessage("Employee name is invalid");

            RuleFor(x => x.attachments)
                .Must(x => x.value.Count <= 5).When(x => x.attachments != null)
                .WithMessage("The number of attachments must not exceed 5.");
            RuleForEach(x => x.attachments.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");
           
            RuleFor(x =>x.reportingType).NotEmpty().NotNull().WithMessage("Reporting Type is required");
            RuleFor(x =>x.reportingType.key).NotEmpty().NotNull().When(x=>x.reportingType!= null).WithMessage("Reporting Type is required");
            RuleFor(x => x.reportingType.text).NotEmpty().NotNull().When(x => x.reportingType != null).WithMessage("Reporting Type is required");

            RuleFor(x => x.report_businessUnitName).NotEmpty().NotNull().WithMessage("Business Unit Name is required");
            RuleFor(x => x.report_businessUnitName.key).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Business Unit Name is required");
            RuleFor(x => x.report_businessUnitName.text).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Business Unit Name is required");

            RuleFor(x => x.report_divisionName).NotEmpty().NotNull().WithMessage("Division Name is required");
            RuleFor(x => x.report_divisionName.key).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Division Name is required");
            RuleFor(x => x.report_divisionName.text).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Division Name is required");

            RuleFor(x => x.report_departmentName).NotEmpty().NotNull().WithMessage("Department Name is required");
            RuleFor(x => x.report_departmentName.key).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Department Name is required");
            RuleFor(x => x.report_departmentName.text).NotEmpty().NotNull().When(x => x.report_businessUnitName != null).WithMessage("Department Name is required");

            RuleFor(x => x.location).NotEmpty().NotNull().WithMessage("Location is required");
            RuleFor(x => x.location.key).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");
            RuleFor(x => x.location.text).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");

            RuleFor(x => x.subLocation).NotEmpty().NotNull().WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.key).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.text).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");

            RuleFor(x => x.reportingDetails).NotEmpty().NotNull().WithMessage("Reporting Details is required");
        }

    }
}
