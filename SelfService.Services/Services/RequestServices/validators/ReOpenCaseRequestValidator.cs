using DocumentFormat.OpenXml.Math;
using FluentValidation;
using Microsoft.OpenApi.Writers;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.validators.Dto;
using ServiceStack.Script;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class ReOpenCaseRequestValidator : AbstractValidator<ReOpenCaseRequestDto>
    {
        public ReOpenCaseRequestValidator(EmployeeInfoDto empInfo)
        {
            RuleFor(x => x.name[0]).NotEmpty().NotNull().When(x => empInfo.NameEn != null).WithMessage("employeeName is required");
            RuleFor(x => x.name[0]).Must(x => x.ToLower().Equals(empInfo.GivenName?.ToLower()) || x.ToLower().Equals(empInfo.NameEn?.ToLower())).When(x => empInfo.NameEn != null && x.name != null).WithMessage("employeeName is not correct");

            RuleFor(x => x.department[0]).NotEmpty().NotNull().When(x => empInfo.DepartmentName != null).WithMessage("department is required");
            RuleFor(x => x.department[0]).Must(x => x.ToLower().TrimEnd().Equals(empInfo.DepartmentName?.ToLower().TrimEnd())).When(x => empInfo.DepartmentName != null && x.department != null).WithMessage("department is not correct");

            RuleFor(x => x.taxType).NotEmpty().NotNull().WithMessage("TaxType is required");
            RuleFor(x => x.taxType.key).NotEmpty().NotNull().When(x => x.taxType != null).WithMessage("TaxType is required");
            RuleFor(x => x.taxType.text).NotEmpty().NotNull().When(x => x.taxType != null).WithMessage("TaxType is required");

            RuleFor(x => x.typeOfRequest).NotEmpty().NotNull().WithMessage("TypeOfRequest is required");
            RuleFor(x => x.typeOfRequest.key).NotEmpty().NotNull().When(x => x.typeOfRequest != null).WithMessage("TypeOfRequest is required");
            RuleFor(x => x.typeOfRequest.text).NotEmpty().NotNull().When(x => x.typeOfRequest != null).WithMessage("TypeOfRequest is required");



            RuleFor(x => x.description).NotEmpty().NotNull().WithMessage("description is Required");
            RuleFor(x => x.description[0]).NotEmpty().NotNull().When(x => x.description != null).WithMessage("description is Required");
            RuleFor(x => x.description[0]).Must(x => x.Length >= 2 && x.Length <= 5000).When(x => x.description != null).WithMessage("description minumim number of letter is 2 and maximum number of letters is 5000");

            RuleFor(x => x.RETTReferenceNumber[0]).Must(x => x.Length >= 6 && x.Length <= 12).When(x => x.RETTReferenceNumber != null && x.typeOfRequest.key == "SingleAuditCase" && x.taxType.key == "RealEstateTransactions").WithMessage("RETTReferenceNumber minumim number of letter is 6 and maximum number of letters is 12");

            RuleFor(x => x.ReasonToReopen[0]).Must(x => x.Length <= 500).When(x => x.ReasonToReopen != null && x.typeOfRequest.key == "SingleAuditCase").WithMessage("reason to reopen maximum number of letters is 500");

            RuleFor(x => x.tin[0]).NotEmpty().NotNull().When(x => x.typeOfRequest != null && x.typeOfRequest.key == "SingleAuditCase").WithMessage("TIN is Required");
            RuleFor(x => x.tin[0]).Must(x => x.Length == 10).When(x => x.typeOfRequest != null && x.typeOfRequest.key == "SingleAuditCase" && x.tin != null).WithMessage("TIN must be 10 digits");

            RuleFor(x => x.companyName[0]).Must(x => x.Length > 1 && x.Length <= 100).When(x => x.companyName != null && x.typeOfRequest.key == "SingleAuditCase").WithMessage("company name maximum number of letters is 500");

            RuleFor(x => x.CaseID[0]).NotEmpty().NotNull().When(x => x.typeOfRequest != null && x.taxType != null && x.typeOfRequest.key == "SingleAuditCase" && taxTypes.Contains(x.taxType.key)).WithMessage("CaseID is Required");
            RuleFor(x => x.CaseID[0]).Must(x => x.Length == 12).When(x => x.CaseID != null && x.typeOfRequest != null && x.taxType != null && x.typeOfRequest.key == "SingleAuditCase" && taxTypes.Contains(x.taxType.key)).WithMessage("CaseID must be 12 digits");

            RuleFor(x => x.DeclarationNumber[0]).NotEmpty().NotNull().When(x => x.typeOfRequest != null && x.taxType != null && x.typeOfRequest.key == "SingleAuditCase" && taxTypes.Contains(x.taxType.key)).WithMessage("DeclarationNumber is Required");
            RuleFor(x => x.DeclarationNumber[0]).Must(x => x.Length == 11).When(x => x.DeclarationNumber != null && x.typeOfRequest != null && x.taxType != null && x.typeOfRequest.key == "SingleAuditCase" && taxTypes.Contains(x.taxType.key)).WithMessage("DeclarationNumber must be 11 digits");

            RuleFor(x => x.TaxPeriod[0]).Must(x => x.Length == 5).When(x => x.TaxPeriod != null && x.typeOfRequest != null && x.taxType != null && x.typeOfRequest.key == "SingleAuditCase" && taxTypes.Contains(x.taxType.key)).WithMessage("TaxPeriod must be 5 digits");

            RuleFor(x => x.attachments2).NotEmpty().NotNull().When(x => x.typeOfRequest != null && x.typeOfRequest.key == "MultipleAuditCase").WithMessage("Attachments is required");

            RuleFor(x => x.attachments2)
                .Must(x => x.Count <= 3).When(x => x.attachments2 != null)
                .WithMessage("The number of Attachments must not exceed 3.");
            RuleForEach(x => x.attachments2)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments2 != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments2 != null)
            .WithMessage("Invalid attachment size.");


            RuleFor(x => x.attachments)
                .Must(x => x.Count <= 3).When(x => x.attachments != null)
                .WithMessage("The number of Attachments must not exceed 3.");
            RuleForEach(x => x.attachments)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");

        }
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> taxTypes = new List<string>() { "TransactionPricingProcess", "Post-AuditProcess", "ExciseTax", "ValueAddedTax(VAT)", "withholdingTax", "Zakatandincometax" };

    }
}
