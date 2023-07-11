using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml.ConditionalFormatting;
using SelfService.Entities.Consts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SelfService.Services.Services.ExternalDataSharingService.Dto
{
    public class EDSBoolean : EDSCombo
    {
        public bool isSelected { get; set; }
    }

    public class EDSCombo
    {
        [Required]
        [MaxLength(Constants.MaxLength500Validation)]
        public string key { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        [Required]
        public string text { get; set; }
    }


    public class ExternaldataSharingFormDto
    {
        public EDSCombo entityType { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        public string entityName { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        [Required]
        public string requesterName { get; set; }
        [MaxLength(Constants.MaxLength20Validation)]
        [Required]
        public string contactNumber { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        [EmailAddress]
        public string emailAddress { get; set; }
        public EDSCombo requestType { get; set; }
        public EDSCombo reportDuration { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        [Required]
        public string purposeOfDataRequest { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        [Required]
        public string descriptionofDataRequested { get; set; }
        public EDSBoolean isDataSharingAgreement { get; set; }
        public EDSBoolean doesContainPersonalIdentifiable { get; set; }
        public EDSBoolean doesRequesterRepresentDataManagement { get; set; }
        public EDSBoolean isThereLegalJustification { get; set; }
        [MaxLength(Constants.MaxLength500Validation)]
        public string descriptionOfLegalJustification { get; set; }
        [MaxLength(Constants.MaxLength1000Validation)]
        public string details { get; set; }

        public bool IsModelStateValid()
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(this, null, null);

            Validator.TryValidateObject(this, context, results, true);
            var entityNameValidationResult = CustomEntityNameValidation(entityName, entityType);
            if (entityNameValidationResult == null)
                entityName = null;
            else
                results.Add(entityNameValidationResult);

            var legalJustificationValidationResult = CustomDescriptionOfLegalJustification(descriptionOfLegalJustification, isThereLegalJustification);
            if (legalJustificationValidationResult == null)
                entityName = null;
            else
                results.Add(legalJustificationValidationResult);


            var properties = GetType().GetProperties();

            foreach (var property in properties)
            {
                if (property.PropertyType.IsClass && property.GetValue(this) != null)
                {
                    var nestedObject = property.GetValue(this);
                    var nestedContext = new ValidationContext(nestedObject, context, null);
                    var nestedResults = new List<ValidationResult>();

                    Validator.TryValidateObject(nestedObject, nestedContext, nestedResults, true);

                    foreach (var result in nestedResults)
                    {
                        var nestedMemberNames = new List<string>(result.MemberNames);
                        nestedMemberNames.Insert(0, property.Name);
                        results.Add(new ValidationResult(result.ErrorMessage, nestedMemberNames));
                    }
                }
            }
            return results.Count == 0;
        }

        ValidationResult? CustomEntityNameValidation(string entityName, EDSCombo entityType)
        {
            if (entityType.key != "Individuals")
            {
                if (string.IsNullOrWhiteSpace(entityName))
                {
                    return new ValidationResult($"{nameof(entityName)} is required");
                }
            }
            return null;
        }

        ValidationResult? CustomDescriptionOfLegalJustification(string descriptionOfLegalJustification, EDSBoolean isThereLegalJustification)
        {
            if (entityType.key == "Yes")
            {
                if (string.IsNullOrWhiteSpace(descriptionOfLegalJustification))
                {
                    return new ValidationResult($"{nameof(descriptionOfLegalJustification)} is required");
                }
            }
            return null;
        }

    }
}
