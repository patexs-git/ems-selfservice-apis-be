using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using Microsoft.EntityFrameworkCore.Internal;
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
    public class AssetTransferFormValidator : AbstractValidator<AssetTransferDto>
    {
        List<string> allowedExtensions = new List<string>() { "jpg", "png", "jpeg", "pdf", "xls", "xlsx", "ppt", "pptx", "doc", "docx", "txt", "rar", "crt", "zip", "p7b" };
        List<string> devicesDDL = new List<string>() { "Ciscovideocall", "PCLaptopSupport", "PersonalComputer", "Headset", "CallCenterHeadset", "Screen", "PrinterSupport", "Mouse", "Tablet", " KeyBoard", "Scanner", "Phone"};

        public AssetTransferFormValidator(EmployeeInfoDto empInfo, List<UserDepartmentInfo> toEmpInfo, List<UserAssetsResponse> assets)
        {

            RuleFor(x => x).Must(x=> assets != null  && assets.Any()).WithMessage("User have no assets");

            RuleFor(x => x.employeeName).NotEmpty().NotNull().When(x => empInfo.GivenName != null).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeName).Must(x => x.ToLower().Equals(empInfo.GivenName?.ToLower())).WithMessage("employeeName is not correct");
            RuleFor(x => x.employeeNumber).NotEmpty().NotNull().When(x => empInfo.EmployeeId != null).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.employeeNumber).Must(x => x.ToLower().Equals(empInfo.EmployeeId?.ToLower())).WithMessage("employeeNumber is not correct");
            RuleFor(x => x.division).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name != null).WithMessage("division is not correct");
            RuleFor(x => x.division).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name?.ToLower())).When(x => x.division != null).WithMessage("division is not correct");
            RuleFor(x => x.businessUnit).NotEmpty().NotNull().When(x => empInfo.BusinessUnit != null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.businessUnit).Must(x => x.ToLower().Equals(empInfo.BusinessUnit?.ToLower())).When(x => x.businessUnit != null).WithMessage("businessUnit is not correct");
            RuleFor(x => x.department).NotNull().NotEmpty().When(x => empInfo.DepartmentName != null || empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name != null).WithMessage("department is not correct");
            RuleFor(x => x.department).Must(x => x.ToLower().TrimEnd().Equals(empInfo.DepartmentName?.ToLower().TrimEnd()) || x.ToLower().Equals(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name?.ToLower().TrimEnd())).When(x => x.department != null).WithMessage("department is not correct");
            RuleFor(x => x.mobileNumber).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoAd?.Phone != null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.mobileNumber).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.mobileNumber != null).WithMessage("mobileNumber is not correct");
            RuleFor(x => x.employeePhoneExt).NotEmpty().NotNull().When(x => empInfo.UserProfileInfoAd?.Phone != null).WithMessage("employeePhoneExt is not correct");
            RuleFor(x => x.employeePhoneExt).Must(x => x.ToLower().Equals(empInfo.UserProfileInfoAd?.Phone?.ToLower())).When(x => x.employeePhoneExt != null).WithMessage("employeePhoneExt is not correct");

            RuleFor(x => x).Must(x=>toEmpInfo != null && toEmpInfo.Any()).WithMessage("department users list is required");
            RuleFor(x => x.selectReceiverName).NotEmpty().NotNull().WithMessage("selectReceiverName is required");
          
            RuleFor(x => x.selectReceiverName).Must(x => toEmpInfo.Any(a=>a.userInfo.id == x.employeeNumber && a.userInfo.name == x.text && a.userInfo.mobile == x.mobileNumber && a.userInfo.email == x.email
            &&(a.division.arName == x.division || a.division.enName == x.division )
            &&(a.businessUnit.arName == x.businessUnit || a.businessUnit.enName == x.businessUnit )
            &&(a.department.arName == x.department || a.department.enName == x.department)
            )).When(x => x.selectReceiverName != null && toEmpInfo != null).WithMessage("Receiver is not correct");
          
             RuleFor(x => x).Must(x => toEmpInfo.Any(a=>a.userInfo.id == x.employeeNumberReceiver && a.userInfo.name == x.employeeNameReceiver 
            &&(a.division.arName == x.divisionReceiver || a.division.enName == x.divisionReceiver)
            &&(a.businessUnit.arName == x.businessUnitReceiver || a.businessUnit.enName == x.businessUnitReceiver )
            &&(a.department.arName == x.departmentReceiver || a.department.enName == x.departmentReceiver)
            )).When(x => x.selectReceiverName != null && toEmpInfo != null).WithMessage("Receiver is not correct");
          
            RuleFor(x => x).Must(x=> assets != null  && assets.Any()).WithMessage("User have no assets");

            
            RuleFor(x => x.assetsDDL).NotEmpty().NotNull().WithMessage("assetsDDL is required");
            RuleFor(x => x.assetsDDL.key).NotEmpty().NotNull().When(x => x.assetsDDL != null).WithMessage("assetsDDL is required");
            RuleFor(x => x.assetsDDL.text).NotEmpty().NotNull().When(x => x.assetsDDL != null).WithMessage("assetsDDL is required");
            RuleFor(x => x.assetsDDL.key).Must(x => assets.Any(a=>a.instanceID == x )).When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("Invalid assetsDDL selection");

            RuleFor(x => x.instanceID).NotEmpty().NotNull().When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("instanceID is required");
            RuleFor(x => x.manufacturer).NotEmpty().NotNull().WithMessage("manufacturer is required");
            RuleFor(x => x.modelNumber).NotEmpty().NotNull().WithMessage("modelNumber is required");
            RuleFor(x => x.serialNumber).NotEmpty().NotNull().WithMessage("serialNumber is required");
            
            RuleFor(x => x.instanceID).Must(x=> assets.Any(a=> a.instanceID == x)).When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("instanceID is Invalid");
            RuleFor(x => x).Must(x => assets.Any(a => a.instanceID == x.instanceID && (a.assetManufacturer == x.manufacturer || a.assetManufacturer == null))).When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("manufacturer is Invalid");
            RuleFor(x => x).Must(x => assets.Any(a => a.instanceID == x.instanceID &&( a.modelNumber == x.modelNumber||a.modelNumber == null))).When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("modelNumber is Invalid");
            RuleFor(x => x).Must(x => assets.Any(a => a.instanceID == x.instanceID && (a.serialNumber == x.serialNumber || a.serialNumber == null))).When(x => x.assetsDDL != null && x.assetsDDL.key != "others").WithMessage("serialNumber is Invalid");

            RuleFor(x => x.location).NotEmpty().NotNull().WithMessage("Location is required");
            RuleFor(x => x.location.key).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");
            RuleFor(x => x.location.text).NotEmpty().NotNull().When(x => x.location != null).WithMessage("Location is required");

            RuleFor(x => x.subLocation).NotEmpty().NotNull().WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.key).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");
            RuleFor(x => x.subLocation.text).NotEmpty().NotNull().When(x => x.subLocation != null).WithMessage("Sub-Location is required");

            RuleFor(x => x.locationReceiver).NotEmpty().NotNull().WithMessage("locationReceiver is required");
            RuleFor(x => x.locationReceiver.key).NotEmpty().NotNull().When(x => x.locationReceiver != null).WithMessage("locationReceiver is required");
            RuleFor(x => x.locationReceiver.text).NotEmpty().NotNull().When(x => x.locationReceiver != null).WithMessage("locationReceiver is required");
            
            RuleFor(x => x.subLocationReceiver).NotEmpty().NotNull().WithMessage("Sub-Location Receiver is required");
            RuleFor(x => x.subLocationReceiver.key).NotEmpty().NotNull().When(x => x.subLocationReceiver != null).WithMessage("Sub-Location Receiver is required");
            RuleFor(x => x.subLocationReceiver.text).NotEmpty().NotNull().When(x => x.subLocationReceiver != null).WithMessage("Sub-Location Receiver is required"); 
            
            RuleFor(x => x.description).NotEmpty().NotNull().WithMessage("Description is required");
            RuleFor(x => x.description).Must(x=>x.Length<=30).WithMessage("Description is required");

            RuleFor(x => x.attachments)
                .Must(x => x.value.Count <= 1).When(x => x.attachments != null)
                .WithMessage("The number of attachments must not exceed 1.");
            RuleForEach(x => x.attachments.value)
                .Must(x => allowedExtensions.Contains(x.Extension.ToLower())).When(x=>x.attachments != null)
                .WithMessage("Invalid attachment extensions.");

            RuleForEach(x => x.attachments.value)
                .Must(x => double.Parse(x.Size) <= 10).When(x => x.attachments != null)
            .WithMessage("Invalid attachment size.");
          

        }
    }
}
