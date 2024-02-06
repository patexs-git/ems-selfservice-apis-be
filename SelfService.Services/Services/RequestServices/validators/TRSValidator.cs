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
    public class TRSRequestValidator : AbstractValidator<TRSDto>
    {
        public TRSRequestValidator()
        {
            
            RuleFor(x => x.Attachments).NotEmpty().NotNull().WithMessage("Attachments is required");

            RuleFor(x => x.Attachments)
                .Must(x => x.Count <= 3).When(x=>x.Attachments != null)
                .WithMessage("The number of Attachments must not exceed 3.");
            RuleForEach(x => x.Attachments)
                .Must(x=>allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.Attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.Attachments)
                .Must(x => double.Parse(x.Size)<=10).When(x => x.Attachments != null)
            .WithMessage("Invalid attachment size.");

        }
        List<string> allowedExtensions = new List<string>() { "ppt","pptx","doc","docx" };      

    }
}
