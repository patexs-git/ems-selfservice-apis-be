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
    public class BrandingFormValidator : AbstractValidator<BrandingFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };

        public BrandingFormValidator()
        {
            RuleFor(x => x.attachments).NotEmpty().NotNull().WithMessage("attachments is required");

            RuleFor(x => x.attachments)
                .Must(x => x.value.Count > 0).When(x => x.attachments != null)
                .WithMessage("attachments is required");
            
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
