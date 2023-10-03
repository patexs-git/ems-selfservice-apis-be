using System;
using System.Linq;
using System.Threading;
using SelfService.Domain.DTO.Request;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.TasksService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapRequest()
        {
            CreateMap<RequestPagedQueryList, RequestPagedList>().ReverseMap();
            CreateMap<TaskPagedQueryList, RequestPagedList>()
                .ForMember(dest => dest.ActiveBpmTaskId, opt => opt.MapFrom(src => src.Id)).ReverseMap();

            CreateMap<Request, RequestPagedList>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.DaysRequested,
                    opt => opt.MapFrom(src => (DateTime.Now - src.CreatedDate).TotalDays))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
                .ForMember(dest => dest.ServiceImage, opt => opt.MapFrom(src => src.Service.ImageUrl))
                .ForMember(dest => dest.IsRequestAgain, opt => opt.MapFrom(src => src.Service.IsRequestAgain))
                .ForMember(dest => dest.PageCode, opt => opt.MapFrom(src => src.Service.PageCode))
                .ForMember(dest => dest.ServiceDto, opt => opt.MapFrom(src => src.Service))
                .ForPath(dest => dest.ServiceName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.Service.NameEn
                            : src.Service.NameAr))
                .ForPath(dest => dest.DisplayServiceName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.Service.DisplayNameEn
                            : src.Service.DisplayNameAr))
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByNameEn
                            : src.CreatedByNameAr))
                .ForPath(dest => dest.Employee.Email,
                    opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForPath(dest => dest.Employee.Domain,
                    opt => opt.MapFrom(src => src.CreatedByEmpDomain))
                .ForPath(dest => dest.Employee.PersonId,
                    opt => opt.MapFrom(src => src.CreatedByPersonId))
                .ForPath(dest => dest.ActiveBpmTaskId,
                    opt => opt.MapFrom(src => src.Tasks.Where(a => !a.IsCompleted).Select(e => e.BpmTaskId).FirstOrDefault()))
                .ForPath(dest => dest.Employee.Position,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByJobTitleEn
                            : src.CreatedByJobTitleAr))
                .ReverseMap();


            CreateMap<Request, ChangeHRPolicyRequestPagedList>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                //.ForMember(dest => dest.DaysRequested,
                // opt => opt.MapFrom(src => (DateTime.Now - src.CreatedDate).TotalDays))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
                //.ForMember(dest => dest.ServiceImage, opt => opt.MapFrom(src => src.Service.ImageUrl))
                //.ForMember(dest => dest.IsRequestAgain, opt => opt.MapFrom(src => src.Service.IsRequestAgain))
                .ForMember(des => des.FormCode, opt => opt.MapFrom(src => src.FormCode))
                .ForMember(des => des.FormVersion, opt => opt.MapFrom(src => src.FormVersion))
                //.ForPath(dest => dest.ServiceName,
                //    opt => opt.MapFrom(src =>
                //        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                //            ? src.Service.NameEn
                //            : src.Service.NameAr))
                //.ForPath(dest => dest.DisplayServiceName,
                //    opt => opt.MapFrom(src =>
                //        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                //            ? src.Service.DisplayNameEn
                //            : src.Service.DisplayNameAr))
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByNameEn
                            : src.CreatedByNameAr))
                .ForPath(dest => dest.Employee.Email,
                    opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForPath(dest => dest.Employee.Domain,
                    opt => opt.MapFrom(src => src.CreatedByEmpDomain))
                .ForPath(dest => dest.Employee.PersonId,
                    opt => opt.MapFrom(src => src.CreatedByPersonId))
                .ForPath(dest => dest.Employee.Position,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByJobTitleEn
                            : src.CreatedByJobTitleAr))
                .ForPath(dest => dest.ViewForm, opt => opt.MapFrom(src => src.SubmittedRowDataJson))
                .ReverseMap();

            CreateMap<Request, Employee>()
                .ForPath(dest => dest.Name,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByNameEn
                            : src.CreatedByNameAr))
                .ForPath(dest => dest.Email,
                    opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForPath(dest => dest.Domain,
                    opt => opt.MapFrom(src => src.CreatedByEmpDomain))
                .ForPath(dest => dest.PersonId,
                    opt => opt.MapFrom(src => src.CreatedByPersonId))
                .ForPath(dest => dest.Id,
                    opt => opt.MapFrom(src => src.CreatedByEmpId))

                .ForPath(dest => dest.Position,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByJobTitleEn
                            : src.CreatedByJobTitleAr));


            CreateMap<Request, RequestPagedListInExcel>()
               .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestOrder))
               .ForMember(dest => dest.DaysRequested,
                   opt => opt.MapFrom(src => (DateTime.Now - src.CreatedDate).TotalDays))
               .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
               .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
               .ForPath(dest => dest.ServiceName,
                   opt => opt.MapFrom(src =>
                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                           ? src.Service.NameEn
                           : src.Service.NameAr))
               .ForPath(dest => dest.DisplayServiceName,
                   opt => opt.MapFrom(src =>
                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                           ? src.Service.DisplayNameEn
                           : src.Service.DisplayNameAr))
               .ForPath(dest => dest.Employee,
                   opt => opt.MapFrom(src =>
                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                           ? src.CreatedByNameEn
                           : src.CreatedByNameAr))
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                   ? src.Status.NameEn
                   : src.Status.NameAr))

               .ForMember(dest => dest.RequestPendingOn, opt => opt.MapFrom(src =>
                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                       ? src.RequestPendingOn.NameEn
                       : src.RequestPendingOn.NameAr))


               .ReverseMap();

            CreateMap<RequestPagedListInExcel, SavingDeductionRequestPagedList>()
                .ReverseMap();

            CreateMap<Request, SavingDeductionRequestPagedList>()
                    .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.CreatedByEmpId))
                    .ForMember(dest => dest.SavingType, opt => opt.MapFrom(src =>
                            src.SavingDeduction != null ?
                                "New" : src.SavingDeductionAction.RequestType.ToString()))
                    .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => _GetEffecvieDate(src.SavingDeduction, src.SavingDeductionAction)))
                .IncludeBase<Request, RequestPagedListInExcel>();

            CreateMap<AddRequestDto, Request>()
                .ForMember(dest => dest.CreatedByEmail, opt => opt.MapFrom(src => src.Employee.Mail))

                .ForMember(dest => dest.CreatedByEmployeeNumber, opt => opt.MapFrom(src => src.Employee.EmployeeId))

                .ForMember(dest => dest.CreatedByJobTitleEn, opt => opt.MapFrom(src => src.Employee.JobTitle))

                .ForMember(dest => dest.CreatedByJobTitleAr,
                    opt => opt.MapFrom(src =>
                        src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic))

                .ForMember(dest => dest.CreatedByDepartmentNameEn,
                    opt => opt.MapFrom(src =>
                        src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name))

                .ForMember(dest => dest.CreatedByDepartmentNameAr,
                    opt => opt.MapFrom(src =>
                        src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name))

                .ForMember(dest => dest.CreatedByNameAr, opt => opt.MapFrom(src => src.Employee.GivenName))

                .ForMember(dest => dest.CreatedByNameEn, opt => opt.MapFrom(src => src.Employee.NameEn))

                .ForMember(dest => dest.CreatedByEmpId, opt => opt.MapFrom(src => src.Employee.EmployeeId))

                .ForMember(dest => dest.CreatedByEmpDomain, opt => opt.MapFrom(src => src.Employee.Domain))

                .ForMember(dest => dest.CreatedByPersonId, opt => opt.MapFrom(src => src.Employee.PersonId))

                .ForMember(dest => dest.CreatedForEmail,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true ? src.CreatedByEmployee.Mail : src.Employee.Mail))

                .ForMember(dest => dest.CreatedForEmployeeNumber,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.EmployeeId
                            : src.Employee.EmployeeId))

                .ForMember(dest => dest.CreatedForJobTitleEn,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.JobTitle
                            : src.Employee.JobTitle))

                .ForMember(dest => dest.CreatedForJobTitleAr,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic
                            : src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.position.nameArabic))

                .ForMember(dest => dest.CreatedForDepartmentNameEn,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name
                            : src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name))

                .ForMember(dest => dest.CreatedForDepartmentNameAr,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name
                            : src.Employee.UserProfileInfoErp.data.genericProfile.jobInfo.department.name))

                .ForMember(dest => dest.CreatedForNameAr,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.GivenName
                            : src.Employee.GivenName))

                .ForMember(dest => dest.CreatedForNameEn,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true ? src.CreatedByEmployee.Name : src.Employee.Name))

                .ForMember(dest => dest.CreatedForEmpId,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.EmployeeId
                            : src.Employee.EmployeeId))

                .ForMember(dest => dest.CreatedForEmpDomain,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.Domain
                            : src.Employee.Domain))

                .ForMember(dest => dest.CreatedForPersonId,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.PersonId
                            : src.Employee.PersonId))

                .ForMember(dest => dest.CreatedForUserId,
                    opt => opt.MapFrom(src =>
                        src.OnBehalf != null && src.OnBehalf == true
                            ? src.CreatedByEmployee.UserProfileInfoAd.MailNickname
                            : src.Employee.UserProfileInfoAd.MailNickname))

                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Employee.UserProfileInfoAd.MailNickname))

                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ReverseMap().ForAllMembers(e => e.AllowNull());

            CreateMap<Request, RequestExcelReportDto>()
                .ForPath(dest => dest.PendingWith, opt => opt.MapFrom(src => src.RequestPendingOn.NameEn))
                .ForPath(dest => dest.PendingWithAr, opt => opt.MapFrom(src => src.RequestPendingOn.NameAr))
                .ForPath(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.CreatedByNameEn))
                .ForPath(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.CreatedByNameAr))
                .ForPath(dest => dest.EmployeeTitle, opt => opt.MapFrom(src => src.CreatedByJobTitleEn))
                .ForPath(dest => dest.EmployeeTitleAr, opt => opt.MapFrom(src => src.CreatedByJobTitleAr))
                .ForPath(dest => dest.EmployeeDepartmentName, opt => opt.MapFrom(src => src.CreatedByDepartmentNameEn))
                .ForPath(dest => dest.EmployeeDepartmentNameAr,
                    opt => opt.MapFrom(src => src.CreatedByDepartmentNameAr))
                .ForMember(dest => dest.PersonId, opt => opt.MapFrom(src => src.CreatedByPersonId))
                .ForMember(dest => dest.EmployeeNumber, opt => opt.MapFrom(src => src.CreatedByEmployeeNumber))
                .ForPath(dest => dest.Status, opt => opt.MapFrom(src => src.Status.NameEn))
                .ForPath(dest => dest.StatusAr, opt => opt.MapFrom(src => src.Status.NameAr))
                .ForPath(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.NameEn))
                .ForPath(dest => dest.ServiceNameAr, opt => opt.MapFrom(src => src.Service.NameAr))
                .ForPath(dest => dest.DisplayServiceName, opt => opt.MapFrom(src => src.Service.DisplayNameEn))
                .ForPath(dest => dest.DisplayServiceNameAr, opt => opt.MapFrom(src => src.Service.DisplayNameAr))
                .ForPath(dest => dest.SubmittedData, opt => opt.MapFrom(src => src.SubmittedRowDataJson))
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.EmployeeEmail, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ReverseMap();


            CreateMap<RequestDetailDto, RequestTemplateDto>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForMember(dest => dest.FirstNameAr, opt => opt.MapFrom(src => src.CreatedByNameAr))
                .ForMember(dest => dest.FirstNameEn, opt => opt.MapFrom(src => src.CreatedByNameEn))
                .ForMember(dest => dest.RequestDateEn, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.RequestDateAr, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForMember(dest => dest.RequestNumberEn, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.RequestNumberAr, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.Status.NameEn))
                .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.Status.NameAr))
                .ForMember(dest => dest.ServiceNameAr, opt => opt.MapFrom(src => src.ServiceNameAr))
                .ForMember(dest => dest.ServiceNameEn, opt => opt.MapFrom(src => src.ServiceNameEn))
                .ForMember(dest => dest.DisplayServiceNameAr, opt => opt.MapFrom(src => src.DisplayServiceNameAr))
                .ForMember(dest => dest.DisplayServiceNameEn, opt => opt.MapFrom(src => src.DisplayServiceNameEn))

                .ForMember(dest => dest.PendingOnEn, opt => opt.MapFrom(src => src.RequestPendingOnNameEn))
                .ForMember(dest => dest.PendingOnAr, opt => opt.MapFrom(src => src.RequestPendingOnNameAr))
                .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.Status.StatusCode))
                .ForMember(dest => dest.StatusColor, opt => opt.MapFrom(src => src.Status.StatusColor))
                .ReverseMap();

            CreateMap<Request, RequestTemplateDto>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForMember(dest => dest.FirstNameAr, opt => opt.MapFrom(src => src.CreatedByNameAr))
                .ForMember(dest => dest.FirstNameEn, opt => opt.MapFrom(src => src.CreatedByNameEn))
                .ForMember(dest => dest.RequestDateEn, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.RequestDateAr, opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForMember(dest => dest.RequestNumberEn, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.RequestNumberAr, opt => opt.MapFrom(src => src.RequestOrder))
                .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.Status.NameEn))
                .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.Status.NameAr))
                .ForMember(dest => dest.ServiceNameAr, opt => opt.MapFrom(src => src.Service.NameAr))
                .ForMember(dest => dest.ServiceNameEn, opt => opt.MapFrom(src => src.Service.NameEn))
                .ForMember(dest => dest.DisplayServiceNameAr, opt => opt.MapFrom(src => src.Service.DisplayNameAr))
                .ForMember(dest => dest.DisplayServiceNameEn, opt => opt.MapFrom(src => src.Service.DisplayNameEn))

                .ForMember(dest => dest.PendingOnEn, opt => opt.MapFrom(src => src.RequestPendingOn.NameEn))
                .ForMember(dest => dest.PendingOnAr, opt => opt.MapFrom(src => src.RequestPendingOn.NameAr))
                .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.Status.StatusCode))
                .ForMember(dest => dest.StatusColor, opt => opt.MapFrom(src => src.Status.StatusColor))
                .ReverseMap();

            CreateMap<Request, RequestDetailDto>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.Id))
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByNameEn
                            : src.CreatedByNameAr))
                .ForPath(dest => dest.Employee.Domain,
                    opt => opt.MapFrom(src => src.CreatedByEmpDomain))
                .ForPath(dest => dest.Employee.Department,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByDepartmentNameEn
                            : src.CreatedByDepartmentNameAr))
                .ForPath(dest => dest.Employee.Position,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.CreatedByJobTitleEn
                            : src.CreatedByJobTitleAr))
                .ForPath(dest => dest.Employee.Email,
                    opt => opt.MapFrom(src => src.CreatedByEmail))
                .ForPath(dest => dest.Employee.PersonId,
                    opt => opt.MapFrom(src => src.CreatedByEmpId))
                .ForPath(dest => dest.ViewForm, opt => opt.MapFrom(src => src.SubmittedRowDataJson))
                .ForPath(dest => dest.ViewAdditionalForm, opt => opt.MapFrom(src => src.SubmittedForm.SubmittedRowDataJson))

                .ForPath(dest => dest.AdditionalFormCode, opt => opt.MapFrom(src => src.Service.AdditionalFormCode))

                .ForPath(dest => dest.ViewFromMobile, opt => opt.MapFrom(src => src.Service.ViewFromMobile))
                .ForPath(dest => dest.ServiceName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.Service.NameEn
                            : src.Service.NameAr))
                .ForPath(dest => dest.IsRequestAgain,
                    opt => opt.MapFrom(src => src.Service.IsRequestAgain))
                .ForPath(dest => dest.DisplayServiceName,
                    opt => opt.MapFrom(src =>
                        Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                            ? src.Service.DisplayNameEn
                            : src.Service.DisplayNameAr))
                .ForPath(dest => dest.RequestSubmissionMobileVisibilityIos,
                    opt => opt.MapFrom(src => src.Service.RequestSubmissionMobileVisibilityIos))
                .ForPath(dest => dest.RequestSubmissionMobileVisibilityAndroid,
                    opt => opt.MapFrom(src => src.Service.RequestSubmissionMobileVisibilityAndroid))
                .ForPath(dest => dest.HasComments, opt => opt.MapFrom(src => src.Comments.Any()))
                .ForPath(dest => dest.Status.NameEn, opt => opt.MapFrom(src => src.Status.NameEn))
                .ForPath(dest => dest.Status.NameAr, opt => opt.MapFrom(src => src.Status.NameAr))
                .ForPath(dest => dest.Status.Id,
                    opt => opt.MapFrom(src => src.Status.Id))
                .ForPath(dest => dest.Status.Name,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Status.NameEn : src.Status.NameAr))
                .ForPath(dest => dest.Status.StatusCode,
                    opt => opt.MapFrom(src => src.Status.StatusCode))
                .ForPath(dest => dest.Status.StatusColor,
                    opt => opt.MapFrom(src => src.Status.StatusColor))

                .ForPath(dest => dest.ServiceNameAr, opt => opt.MapFrom(src => src.Service.NameAr))
                .ForPath(dest => dest.ServiceNameEn, opt => opt.MapFrom(src => src.Service.NameEn))

                .ForPath(dest => dest.DisplayServiceNameAr, opt => opt.MapFrom(src => src.Service.DisplayNameAr))
                .ForPath(dest => dest.DisplayServiceNameEn, opt => opt.MapFrom(src => src.Service.DisplayNameEn))

                .ForPath(dest => dest.RequestPendingOnNameEn, opt => opt.MapFrom(src => src.RequestPendingOn.NameEn))
                .ForPath(dest => dest.RequestPendingOnNameAr, opt => opt.MapFrom(src => src.RequestPendingOn.NameAr))

                .ReverseMap();

            CreateMap<Request, UpdateSpecialCircumstancesTransferRequestDto>()
                   .ForMember(dest => dest.RequstOrder, opt => opt.MapFrom(src => src.RequestOrder))
                   .ReverseMap();
        }

        private string _GetEffecvieDate(SavingDeduction savingDeduction, SavingDeductionAction savingDeductionAction)
        {
            DateTime? effectiveDate= null;
            if (savingDeduction != null)
            {
                effectiveDate = savingDeduction.EffectiveDate;
            }
            else if (savingDeductionAction != null)
            {
                switch (savingDeductionAction.RequestType)
                {
                    case Entities.Enum.SavingDeductionRequestType.UpdateTheRationPercentage:
                    case Entities.Enum.SavingDeductionRequestType.ContinueTheProgram:
                        effectiveDate = savingDeductionAction.EffectiveDate;
                        break;
                    case Entities.Enum.SavingDeductionRequestType.TemporaryStop:
                        effectiveDate = savingDeductionAction.TemporaryStopDate;
                        break;
                    case Entities.Enum.SavingDeductionRequestType.Withdraw:
                        effectiveDate = savingDeductionAction.WithdrawTerminationDate;
                        break;
                }
            }
            return effectiveDate == null ? "" : effectiveDate.Value.ToString(Constants.DateFormat);
        }
    }
}