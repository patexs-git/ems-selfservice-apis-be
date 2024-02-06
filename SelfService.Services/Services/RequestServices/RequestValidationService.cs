using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using Newtonsoft.Json;
using RestSharp.Serialization.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Integration.Dto;
using SelfService.Integration.Repositories.AssetsRepository;
using SelfService.Integration.Repositories.UserRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.DashboardService;
using SelfService.Services.Services.RequestServices.Dto.RequestModel;
using SelfService.Services.Services.RequestServices.validators;
using SelfService.Services.Services.RequestServices.validators.Dto;
using SelfService.Services.Services.UserServices;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.RequestServices
{
    public class RequestValidationService:IRequestValidationService
    {
        public RequestValidationService(IUserCacheService userCacheService, IAssetsRepository dashboardService, IRequestsValidationIntegRepository validationIntegRepository, ISystemConfigurationsRepository configurationsRepository)
        {
            _userCacheService = userCacheService;
            _configurationsRepository = configurationsRepository;
            _dashboardService = dashboardService;
            _validationIntegRepository = validationIntegRepository;
        }

        public IUserCacheService _userCacheService { get; }
        public IAssetsRepository _dashboardService { get; }
        public ISystemConfigurationsRepository _configurationsRepository { get; }
        public IRequestsValidationIntegRepository _validationIntegRepository { get; }

        //Business
        public async Task<FluentValidation.Results.ValidationResult> IsValid(Guid serviceId, EmployeeInfoDto empInfo, EmployeeInfoDto empForInfo,
            InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null)
        {
            var formCode = payload.FormCode;
            var formPayLoad = payload.Payload;
            var result = new FluentValidation.Results.ValidationResult();
            switch (formCode.ToLower())
            {
                case "buildingaccesscardrequestform":
                    {
                        BuildingAccessCardDto Form = new BuildingAccessCardDto();
                        //Call FillObject In case of dynamic service
                        ValidationGenerator.FillObject<BuildingAccessCardDto>(Form, formPayLoad);
                        BuildingAccessCardRequestValidator validator = new BuildingAccessCardRequestValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "trs":
                    {
                        TRSDto Form = new TRSDto();
                        //Call FillObject In case of dynamic service
                        ValidationGenerator.FillObject<TRSDto>(Form, formPayLoad);
                        TRSRequestValidator validator = new TRSRequestValidator();
                        result = validator.Validate(Form);
                        break;
                    }
                case "re-opencaserequestform":
                    {
                        ReOpenCaseRequestDto Form = new ReOpenCaseRequestDto();
                        //Call FillObject In case of dynamic service
                        ValidationGenerator.FillObject<ReOpenCaseRequestDto>(Form, formPayLoad);
                        ReOpenCaseRequestValidator validator = new ReOpenCaseRequestValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "contentrequestform":
                    {
                        BrandingFormDto Form = JsonConvert.DeserializeObject<BrandingFormDto>(formPayLoad[1].value[0].ToString());
                        BrandingFormValidator validator = new BrandingFormValidator();
                        result = validator.Validate(Form);
                        break;
                    }
                case "designrequestform":
                    {
                        BrandingFormDto Form = JsonConvert.DeserializeObject<BrandingFormDto>(formPayLoad[1].value[0].ToString());
                        BrandingFormValidator validator = new BrandingFormValidator();
                        result = validator.Validate(Form);
                        break;
                    }
                case "reportingviolationform":                    
                    {
                        //Direct deserialization In case of custom service
                        ReportingViolationFormDto Form = JsonConvert.DeserializeObject<ReportingViolationFormDto>(formPayLoad[1].value[0].ToString());
                        ReportingViolationValidator validator = new ReportingViolationValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "releaseapprovalform":
                    {
                        ReleaseApprovalFormDto Form = JsonConvert.DeserializeObject<ReleaseApprovalFormDto>(formPayLoad[1].value[0].ToString());
                        ReleaseApprovalFormValidator validator = new ReleaseApprovalFormValidator();
                        result = validator.Validate(Form);
                        break;
                    }
                case "registerassetrequestform":
                    {
                        RegisterAssetDto Form = JsonConvert.DeserializeObject<RegisterAssetDto>(formPayLoad[1].value[0].ToString());
                        RegisterAssetFormValidator validator = new RegisterAssetFormValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "assetreturnrequestform":
                    {
                        var assetsResponse = await _dashboardService.GetAssets(empInfo.MailNickname);
                        var assets = (UserAssetsResponseDto) assetsResponse.Result.Data;
                        AssetReturnDto Form = JsonConvert.DeserializeObject<AssetReturnDto>(formPayLoad[1].value[0].ToString());
                        AssetReturnFormValidator validator = new AssetReturnFormValidator(empInfo, assets?.data);
                        result = validator.Validate(Form);
                        break;
                    }
                case "assettransferrequestform":
                    {
                        var departmentUsers = await _validationIntegRepository.GetEmployeesUnderDepartmentCode(empInfo.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.code);
                        var assetsResponse = await _dashboardService.GetAssets(empInfo.MailNickname);
                        var assets = (UserAssetsResponseDto) assetsResponse.Result.Data;
                        AssetTransferDto Form = JsonConvert.DeserializeObject<AssetTransferDto>(formPayLoad[1].value[0].ToString());
                        AssetTransferFormValidator validator = new AssetTransferFormValidator(empInfo, departmentUsers?.ToList(), assets?.data);
                        result = validator.Validate(Form);
                        break;
                    }
                case "accessmanagementform":
                    {
                        var policyAcknowledgment =await _configurationsRepository.GetSystemConfigurationByKey("DECLARATION_OF_ACKNOWLEDGEMENT");
                        AccessManagmentFormDto Form = JsonConvert.DeserializeObject<AccessManagmentFormDto>(formPayLoad[1].value[0].ToString());
                        AccessMangmentFormValidator validator = new AccessMangmentFormValidator(empInfo, policyAcknowledgment);
                        result = validator.Validate(Form);
                        break;
                    }
                case "requestcarfuelform":
                    {
                        CarFuelFormDto Form = JsonConvert.DeserializeObject<CarFuelFormDto>(formPayLoad[1].value[0].ToString());
                        CarFuelFormValidator validator = new CarFuelFormValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "requestcarrepairform":
                    {
                        RequestCarRepairFormDto Form = JsonConvert.DeserializeObject<RequestCarRepairFormDto>(formPayLoad[1].value[0].ToString());
                        RequestCarRepairFormValidator validator = new RequestCarRepairFormValidator(empInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                case "datacenteraccessform":
                    {
                        DataCenterAccessFormDto Form = JsonConvert.DeserializeObject<DataCenterAccessFormDto>(formPayLoad[1].value[0].ToString());
                        DataCenterAccessFormValidator validator = new DataCenterAccessFormValidator(empInfo,empForInfo);
                        result = validator.Validate(Form);
                        break;
                    }
                default:
                    break;
            }

            return result;
        }
    }
}