using FluentValidation;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class RegisterAssetFormValidator : AbstractValidator<RegisterAssetDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> devicesDDL = new List<string>() { "Ciscovideocall", "PCLaptopSupport", "PersonalComputer", "Headset", "CallCenterHeadset", "Screen", "PrinterSupport", "Mouse", "Tablet", " KeyBoard", "Scanner", "Phone", "others" };

        public RegisterAssetFormValidator(EmployeeInfoDto empInfo)
        {

            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empInfo.GivenName != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empInfo.GivenName?.ToLower())).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeNumber).NotEmpty().NotNull().When(x=> empInfo.EmployeeId != null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.employeeNumber).Must(x => x.ToLower().Equals(empInfo.EmployeeId?.ToLower())).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.division).NotEmpty().NotNull().When(x=>empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name!= null).WithMessage("division is not correct");
            RuleFor(x => x.division).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name?.ToLower())).When(x=>x.division != null).WithMessage("division is not correct");
            RuleFor(x => x.businessUnit).NotEmpty().NotNull().When(x => empInfo.BusinessUnit != null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.businessUnit).Must(x => x.ToLower().Equals(empInfo.BusinessUnit?.ToLower())).When(x => x.businessUnit != null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.department).NotNull().NotEmpty().When(x => empInfo.DepartmentName != null || empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empInfo.DepartmentName?.ToLower().TrimEnd()) || x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name?.ToLower().TrimEnd())).When(x => x.department != null).WithMessage("department is not correct");
            RuleFor(x => x.mobileNumber).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoAd?.Phone != null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.mobileNumber).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.mobileNumber != null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.employeePhoneExt).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoAd?.Phone != null).WithMessage("employeePhoneExt is not correct");
            RuleFor(x => x.employeePhoneExt).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.employeePhoneExt != null).WithMessage("employeePhoneExt is not correct");

            RuleFor(x => x.location).NotEmpty().NotNull().WithMessage("Location is required");
            RuleFor(x => x.location.key).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");
            RuleFor(x => x.location.text).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");

            RuleFor(x => x.device).NotEmpty().NotNull().WithMessage("Device is required");
            RuleFor(x => x.device.key).NotEmpty().NotNull().When(x => x.device != null).WithMessage("Device is required");
            RuleFor(x => x.device.text).NotEmpty().NotNull().When(x => x.device != null).WithMessage("Device is required");
            RuleFor(x => x.device.key).Must(x => devicesDDL.Contains(x)).When(x => x.device != null).WithMessage("Device is Invalid");

            RuleFor(x => x.subLocation).NotEmpty().NotNull().WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.key).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.text).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");

            RuleFor(x => x.description).NotEmpty().NotNull().WithMessage("Description is required");
      
            RuleFor(x => x.attachments)
                .Must(x => x.value.Count <= 1).When(x => x.attachments != null)
                .WithMessage("The number of attachments must not exceed 1.");
            RuleForEach(x => x.attachments.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");
          

        }
    }
}
