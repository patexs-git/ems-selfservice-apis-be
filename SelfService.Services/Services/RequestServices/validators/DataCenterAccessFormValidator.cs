using FluentValidation;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class DataCenterAccessFormValidator : AbstractValidator<DataCenterAccessFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };

        public DataCenterAccessFormValidator(EmployeeInfoDto empInfo, EmployeeInfoDto empForInfo)
        {

            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empInfo.Name != null && empForInfo == null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empInfo.Name?.ToLower())).When(x=> empForInfo == null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeNumber).NotEmpty().NotNull().When(x => empInfo.PersonId != null && empForInfo == null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeNumber).Must(x => x.ToLower().Equals(empInfo.PersonId?.ToLower())).When(x => empForInfo == null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.division).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name != null && empForInfo == null).WithMessage("division is not correct");
            RuleFor(x => x.division).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name?.ToLower())).When(x => x.division != null && empForInfo == null)
                .WithMessage("division is not correct");
            RuleFor(x => x.businessunit).NotEmpty().NotNull().When(x => empInfo.BusinessUnit != null && empForInfo == null).WithMessage("businessunit is not correct");
            RuleFor(x => x.businessunit).Must(x => x.ToLower().Equals(empInfo.BusinessUnit?.ToLower())).When(x => x.businessunit != null && empForInfo == null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.department).NotEmpty().NotNull().When(x => (empInfo.DepartmentName != null|| empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null) && empForInfo == null).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empInfo.DepartmentName?.ToLower().TrimEnd()) || x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name?.ToLower().TrimEnd()))
                .When(x => x.department != null && empForInfo == null).WithMessage("department is not correct");
            RuleFor(x => x.mobileNumber).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoAd?.Phone != null && empForInfo == null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.mobileNumber).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.mobileNumber != null && empForInfo == null).WithMessage("mobileNumber is not correct");

            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empForInfo != null && empForInfo.Name != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empForInfo.MailNickname?.ToLower())).When(x=> empForInfo != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeNumber).NotEmpty().NotNull().When(x => empForInfo != null && empForInfo.EmployeeId != null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.employeeNumber).Must(x => x.ToLower().Equals(empForInfo.EmployeeId?.ToLower())).When(x => empForInfo != null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.division).NotEmpty().NotNull().When(x => empForInfo != null && empForInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name != null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.division).Must(x => x.ToLower().Equals(empForInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name?.ToLower())).When(x => x.division != null && empForInfo != null)
                .WithMessage("division is not correct");
            RuleFor(x => x.businessunit).NotEmpty().NotNull().When(x => empForInfo != null && empForInfo.BusinessUnit != null).WithMessage("BusinessUnit is not correct");
            RuleFor(x => x.businessunit).Must(x => x.ToLower().Equals(empForInfo.BusinessUnit?.ToLower())).When(x => x.businessunit != null && empForInfo != null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.department).NotEmpty().NotNull().When(x => empForInfo != null && (empForInfo.DepartmentName != null || empForInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null) ).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empForInfo.DepartmentName?.ToLower().TrimEnd()) || x.ToLower().Equals(empForInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name?.ToLower().TrimEnd()))
                .When(x => x.department != null && empForInfo != null).WithMessage("department is not correct");
            RuleFor(x => x.mobileNumber).NotEmpty().NotNull().When(x => empForInfo != null && empForInfo.UserProfileInfoAd?.Phone != null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.mobileNumber).Must(x => x.ToLower().Equals(empForInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.mobileNumber != null && empForInfo != null).WithMessage("mobileNumber is not correct");

            
            RuleFor(x => x.Attachments)
                .Must(x => x.Count <= 5).When(x => x.Attachments != null)
                .WithMessage("The number of attachments must not exceed 5.");
            RuleForEach(x => x.Attachments)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.Attachments != null)
                .WithMessage("Invalid attachment extensions.");
            RuleForEach(x => x.Attachments)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.Attachments != null)
            .WithMessage("Invalid attachment size.");
          

        }
    }
}
