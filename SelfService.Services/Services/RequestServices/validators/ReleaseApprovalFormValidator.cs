using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class ReleaseApprovalFormValidator : AbstractValidator<ReleaseApprovalFormDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };

        public ReleaseApprovalFormValidator()
        {
            int number;
            RuleFor(x => x.releaseDescription).NotEmpty().NotNull().WithMessage("Release Description is required");
            RuleFor(x => x.impactedSystems).NotEmpty().NotNull().WithMessage("Impact Systems is required");
            RuleFor(x => x.impactDescription).NotEmpty().NotNull().WithMessage("Impact Description is required");
            RuleFor(x => x.releaseStartDate).NotEmpty().NotNull().WithMessage("Release Start Date is required");
            RuleFor(x => x.releaseEndDate).NotEmpty().NotNull().WithMessage("Release End Date is required");
            RuleFor(x => x.crNumber).NotEmpty().NotNull().When(x=>x.releaseItemsTable == null || !x.releaseItemsTable.Any()).WithMessage("crNumber is required");
            RuleFor(x => x.crNumber).Must(x=>x > 0).When(x=> x.crNumber != null).WithMessage("crNumber is invalid");
            RuleFor(x => x.crqId).NotEmpty().NotNull().When(x => x.releaseItemsTable == null || !x.releaseItemsTable.Any()).WithMessage("crqId is required");
            RuleFor(x => x.crqId).Must(x => x.Split(",").Any() && x.Split(",").All(i=>int.TryParse(i, out number))).When(x => x.crNumber != null).WithMessage("crqId is invalid");

            RuleFor(x => x.releaseItemsTable).Must(x=> x.All(a=>a.crNumber_from_control>0)).When(x=>x.releaseItemsTable != null && x.releaseItemsTable.Any()).WithMessage("crNumber is invalid");

            RuleFor(x => x.releaseItemsTable).Must(r=>r.All(x => x.crqId_from_control.Split(",").Any() &&
                    x.crqId_from_control.Split(",").All(i => int.TryParse(i, out number)))).When(x => x.releaseItemsTable != null && x.releaseItemsTable.Any()).WithMessage("crqId_from_control is invalid");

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
