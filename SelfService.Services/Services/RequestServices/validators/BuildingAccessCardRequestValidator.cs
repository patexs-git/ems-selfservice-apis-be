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
    public class BuildingAccessCardRequestValidator : AbstractValidator<BuildingAccessCardDto>
    {
        public BuildingAccessCardRequestValidator(EmployeeInfoDto empInfo)
        {
            //var UserName = empInfo.MailNickname;
            //RuleFor(x => x.accessType).NotNull().NotEmpty().Must(x => employeeTypes.Contains(x.key)).WithMessage("accessType not valid list");
            //RuleFor(x => x.accessType.text).NotEmpty().NotNull().When(x => x.accessType != null).WithMessage("accessType is required");
            //RuleFor(x => x.accessType.key).NotEmpty().NotNull().When(x => x.accessType != null).WithMessage("accessType is required");

            //RuleFor(x => x.requestType).NotNull().NotEmpty().Must(x => requestTypes.Contains(x.key)).WithMessage("requestType not valid list");
            //RuleFor(x => x.requestType.text).NotNull().NotEmpty().When(x => x.requestType != null).WithMessage("requestType is required");
            //RuleFor(x => x.requestType.key).NotNull().NotEmpty().When(x => x.requestType != null).WithMessage("requestType is required");
             
            //RuleFor(x => x.issuanceReason).NotNull().NotEmpty().When(x => x.accessType.key == "RepplacementForDamagedORlost").WithMessage("issuanceReason is required");
            //RuleFor(x => x.issuanceReason.text).NotNull().NotEmpty().When(x => x.accessType.key == "RepplacementForDamagedORlost" && x.issuanceReason != null).WithMessage("issuanceReason is required");
            //RuleFor(x => x.issuanceReason.key).NotNull().NotEmpty().When(x => x.accessType.key == "RepplacementForDamagedORlost" && x.issuanceReason != null).WithMessage("issuanceReason is required");
            
            //int number = 0;            
            //RuleFor(x => x.numberTimesLost).NotNull().NotEmpty().When(x => x.requestType.key == "Lost").WithMessage("numberTimesLost is required");
            //RuleFor(x => x.numberTimesLost[0]).NotNull().NotEmpty().Must(x=>int.TryParse(x,out number)).When(x => x.requestType.key == "Lost").WithMessage("numberTimesLost input is invalid");            
            //RuleFor(x => x.numberTimesLost[0]).NotNull().NotEmpty().Must(x => number > 0 && number < 11).When(x => x.requestType.key == "Lost").WithMessage("numberTimesLost must be more than 0 and less than 11");                           
            //RuleFor(x => x.lossPlace).NotEmpty().NotNull().When(x => x.requestType.key == "Lost").WithMessage("lossPlace is required");
            
            //RuleFor(x => x.name3).NotEmpty().NotNull().WithMessage("name3 is required");

            //RuleFor(x => x.name4).NotEmpty().NotNull().WithMessage("name4 is required");
            //// commented as user can submit requests for others
            ////            RuleFor(x => x.name3[0]).Must(x => x.ToLower().Equals(UserName.ToLower())).WithMessage("User is not correct");
            ////          RuleFor(x => x.name4[0]).Must(x => x.ToLower().Equals(UserName.ToLower())).WithMessage("User is not correct");

            //RuleFor(x => x.EmployeeId2).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("EmployeeId2 is required");
            //RuleFor(x => x.EmployeeId2[0]).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("EmployeeId2 is required");
            //RuleFor(x => x.nationalId).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("nationalId is required");
            //RuleFor(x => x.nationalId[0]).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("nationalId is required");
            //RuleFor(x => x.JobTitle3).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("JobTitle3 is required");
            //RuleFor(x => x.JobTitle3[0]).NotEmpty().NotNull().When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("JobTitle3 is required");
            //RuleFor(x => x.gender).NotNull().NotEmpty().Must(x => genders.Contains(x.key)).When(x => x.accessType.key == "OfficialEmployee" || x.accessType.key == "Trainee").WithMessage("Gender is required");
            
            //RuleFor(x => x.contractorName[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("contractorName is required");
            //RuleFor(x => x.contractorName2[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("contractorName2 is required");
            //RuleFor(x => x.iqama[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("iqama is required");
            //RuleFor(x => x.EmployeeId[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("EmployeeId is required");
            //RuleFor(x => x.contractingCompanyName[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("contractingCompanyName is required");
            //RuleFor(x => x.genderContractor).NotNull().Must(x => genders.Contains(x.key)).When(x => x.accessType.key == "Contractor").WithMessage("genderContractor is required");
            //RuleFor(x => x.JobTitle1[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("JobTitle1 is required");
            //RuleFor(x => x.dateRangeContractor[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("dateRangeContractor is required");
            //RuleFor(x => x.cardExpiryDateContractor[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Contractor").WithMessage("cardExpiryDateContractor is required");
            
            //RuleFor(x => x.dateRangeTrainee).NotEmpty().NotNull().When(x => x.accessType.key == "Trainee").WithMessage("dateRangeTrainee is required");
            //RuleFor(x => x.dateRangeTrainee[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Trainee").WithMessage("dateRangeTrainee is required");
            //RuleFor(x => x.cardExpiryDateTrainee).NotEmpty().NotNull().When(x => x.accessType.key == "Trainee").WithMessage("cardExpiryDateTrainee is required");
            //RuleFor(x => x.cardExpiryDateTrainee[0]).NotEmpty().NotNull().When(x => x.accessType.key == "Trainee").WithMessage("cardExpiryDateTrainee is required");

            
            //RuleFor(x => x.mobileNumber).NotNull().NotEmpty().WithMessage("mobileNumber is required");
            //RuleFor(x => x.mobileNumber[0]).Must(x => int.TryParse(x, out number)).WithMessage("mobileNumber is invalid"); 
            //RuleFor(x => x.mobileNumber[0]).NotEmpty().NotNull().Must(x=>x.Length>0 && x.Length < 11).WithMessage("mobileNumber is required");

            //RuleFor(x => x.officeTelephoneNumber[0]).Must(x => int.TryParse(x, out number)).When(x=>x.officeTelephoneNumber != null).WithMessage("officeTelephoneNumber is invalid");

            //RuleFor(x => x.nationality).NotNull().NotEmpty().WithMessage("nationality is required");
            //RuleFor(x => x.nationality.text).NotEmpty().NotNull().When(x => x.nationality != null).WithMessage("nationality is required");
            //RuleFor(x => x.nationality.key).NotEmpty().NotNull().When(x => x.nationality != null).WithMessage("nationality is required");

            //RuleFor(x => x.BusinessUnit).NotNull().NotEmpty().WithMessage("BusinessUnit is required");
            //RuleFor(x => x.BusinessUnit.text).NotNull().NotEmpty().When(x => x.BusinessUnit != null).WithMessage("BusinessUnit is required");
            //RuleFor(x => x.BusinessUnit.key).NotNull().NotEmpty().When(x => x.BusinessUnit != null).WithMessage("BusinessUnit is required");
            
            //RuleFor(x => x.Location).NotNull().NotEmpty().WithMessage("Location is required");
            //RuleFor(x => x.Location.text).NotNull().NotEmpty().When(x => x.Location != null).WithMessage("Location is required");
            //RuleFor(x => x.Location.key).NotNull().NotEmpty().When(x => x.Location != null).WithMessage("Location is required");
           
            //RuleFor(x => x.SubLocation).NotNull().NotEmpty().WithMessage("SubLocation is required");
            //RuleFor(x => x.SubLocation.text).NotNull().NotEmpty().When(x => x.SubLocation != null).WithMessage("SubLocation is required");
            //RuleFor(x => x.SubLocation.key).NotNull().NotEmpty().When(x => x.SubLocation != null).WithMessage("SubLocation is required");

            RuleFor(x => x.attachments).NotEmpty().NotNull().WithMessage("attachments is required");

            RuleFor(x => x.attachments)
                .Must(x => x.Count <= 5).When(x=>x.attachments != null)
                .WithMessage("The number of attachments must not exceed 5.");
            RuleForEach(x => x.attachments)
                .Must(x=>allowedExtensions.Contains(x.Extension.ToLower())).When(x => x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments)
                .Must(x => double.Parse(x.Size)<=10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");

        }
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls","xlsx", "ppt","pptx","doc","docx","txt","rar","crt","zip","p7b" };
        List<string> employeeTypes = new List<string>()
        {
            "Trainee",
            "Contractor",
            "Official Employee"
        };
        List<string> requestTypes = new List<string>()
        {
            "NewIssuance",
            "AddValidity",
            "RepplacementForDamagedORlost",
            "Renew Card"
        };

        List<string> issuanceReasons = new List<string>()
        {
            "damaged",
            "Lost"
        };
        List<string> genders = new List<string>()
        {
            "Female",
            "Male"
        };

    }
}
