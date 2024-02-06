using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Entities.Entities;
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
    public class AccessMangmentFormValidator : AbstractValidator<AccessManagmentFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> ApplicationsNames = new List<string>() { "Live Chat", "Zakaty", "VOC", "Chatbot", "SMS", "Greeter", "GSTC", "Fatca", "Inquiry Portal", "EOI Portal", "External Portal", "SAMA Portal",
                                                              "GAZT Sahel", "Remedy ITSM", "SAP ERP","CRM","Webex","Microsoft Teams","TeamMate","Data Warehouse","Murasalat-v2","FingerPrint GSTC","Digital Payment Platform","AEOI",
                                                              "RETT - NEW","Inquiry Portal","MLSD","MC-Suspension" };
        List<string> ApplicationsTypes = new List<string>() { "E-Channel", "Enterprise", "Declaration", "Taxation"};

        public AccessMangmentFormValidator(EmployeeInfoDto empInfo, SystemConfigurations policyAcknowledgment)
        {

            RuleFor(x => x.EmpName).NotEmpty().NotNull().WithMessage("employeeName is required");
            RuleFor(x => x.EmpName).Must(x => x.ToLower().Equals(empInfo.DisplayNameErp?.ToLower())|| x.ToLower().Equals(empInfo.Name?.ToLower())).When(x=>x.EmpName != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.EmpEmail).NotEmpty().NotNull().WithMessage("email is required");
            RuleFor(x => x.EmpEmail).Must(x => x.ToLower().Equals(empInfo.Mail?.ToLower())).When(x => x.EmpEmail != null).WithMessage("email is not correct");
            RuleFor(x => x.EmpPhone).NotEmpty().NotNull().WithMessage("EmpPhone is required");
            RuleFor(x => x.EmpPhone).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower()) || x.ToLower().Equals(empInfo.Phone?.ToLower())).When(x => x.EmpPhone != null && (empInfo.UserProfileInfoAd?.Phone != null || empInfo.Phone != null)).WithMessage("phone is not correct");
            RuleFor(x => x.DirectManager).NotEmpty().NotNull().WithMessage("DirectManager is required");
            RuleFor(x => x.DirectManager).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.managerInfo?.name.ToLower()) ||
            x.ToLower().Equals(empInfo.UserProfileInfoAd?.Manager?.Name?.ToLower())).When(x => x.DirectManager != null)
            .WithMessage("Direct Manager is not correct");
            RuleFor(x => x.BusinessUnit).NotEmpty().NotNull().WithMessage("BusinessUnit is required");
            RuleFor(x => x.BusinessUnit).Must(x => x.ToLower().TrimEnd().Equals(empInfo.BusinessUnit?.ToLower().TrimEnd())).When(x => x.BusinessUnit != null).WithMessage("BusinessUnit is not correct");
            RuleFor(x => x.JobTitle).NotEmpty().NotNull().WithMessage("JobTitle is required");
            RuleFor(x => x.JobTitle).Must(x => x.ToLower().TrimEnd().Equals(empInfo.JobTitle?.ToLower().TrimEnd())).When(x => x.JobTitle != null).WithMessage("JobTitle is not correct");

            RuleFor(x => x.ApplicationType).NotEmpty().NotNull().WithMessage("ApplicationType is required");
            RuleFor(x => x.ApplicationType.key).NotEmpty().NotNull().When(x => x.ApplicationType != null).WithMessage("ApplicationType is required");
            RuleFor(x => x.ApplicationType.text).NotEmpty().NotNull().When(x => x.ApplicationType != null).WithMessage("ApplicationType is required");
            RuleFor(x => x.ApplicationType).Must(x => ApplicationsTypes.Any(a=>a == x.key )).When(x => x.ApplicationType != null).WithMessage("Invalid ApplicationType selection");
            
            RuleFor(x => x.ApplicationName).NotEmpty().NotNull().WithMessage("ApplicationName is required");
            RuleFor(x => x.ApplicationName.key).NotEmpty().NotNull().When(x => x.ApplicationName != null).WithMessage("ApplicationName is required");
            RuleFor(x => x.ApplicationName.text).NotEmpty().NotNull().When(x => x.ApplicationName != null).WithMessage("ApplicationName is required");
            //RuleFor(x => x.ApplicationName).Must(x => ApplicationsNames.Any(a=> a == x.key )).When(x => x.ApplicationName != null).WithMessage("Invalid ApplicationName selection"); DDL is not complet

            RuleFor(x => x.payload).Must(x=>x.policyDeclaration == true).When(x => x.payload != null && x.payload.policyDeclaration != null).WithMessage("policyDeclaration is not valid");
            RuleFor(x => x.payload).Must(x=>x.confirmMessage == true).When(x => x.payload != null && x.payload.confirmMessage != null).WithMessage("confirmMessage is not valid");
            RuleFor(x => x.payload).Must(x=>x.policyDeclarationVersion == policyAcknowledgment.ValueEn.Split(",").LastOrDefault()).When(x => x.payload != null && x.payload.policyDeclaration != null).WithMessage("policyDeclarationVersion is not valid");

            RuleFor(x => x.attachments)
                .Must(x => x.value.Count <= 5).When(x => x.attachments != null)
                .WithMessage("The number of attachments must not exceed 5.");

            RuleForEach(x => x.attachments.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");

        }
    }
}
