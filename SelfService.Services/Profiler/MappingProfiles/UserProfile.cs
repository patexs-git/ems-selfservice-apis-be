using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using Youxel.Dtos.UserManager.ProfileDto;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapUserProfile()
        {
            //CreateMap<EmployeeInfoDTO, UserProfileDto>()

            //// Data From AD
            //.ForPath(dest => dest.UserAD.FullNameEN opt.MapFrom(src => src.userProfileInfoAD.Cn); })
            //.ForPath(dest => dest.UserAD.FullNameAR opt.MapFrom(src => src.userProfileInfoAD.GivenName); })
            //.ForPath(dest => dest.UserAD.NationalId opt.MapFrom(src => src.userProfileInfoAD.EmployeeId); })
            //.ForPath(dest => dest.UserAD.Gender opt.MapFrom(src => src.userProfileInfoAD.UserType); })
            //.ForPath(dest => dest.UserAD.EmailAddress opt.MapFrom(src => src.userProfileInfoAD.Mail); })
            //.ForPath(dest => dest.UserAD.EmployeeMobileNum opt.MapFrom(src => src.userProfileInfoAD.Phone); })
            //.ForPath(dest => dest.UserAD.LocationName opt.MapFrom(src => src.userProfileInfoAD.Company); })
            //.ForPath(dest => dest.UserAD.PositionEN opt.MapFrom(src => src.userProfileInfoAD.JobTitle); })
            //.ForPath(dest => dest.UserAD.DepartmentName opt.MapFrom(src => src.userProfileInfoAD.Department); })
            //.ForPath(dest => dest.UserAD.LineMangerEmail, opt => { opt.Condition(s => s.Source.userProfileInfoAD != null && s.Source.userProfileInfoAD.Manager != null); opt.MapFrom(src => src.userProfileInfoAD.Manager.Mail); })
            //.ForPath(dest => dest.UserAD.LineManagerFullName, opt => { opt.Condition(s => s.Source.userProfileInfoAD != null && s.Source.userProfileInfoAD.Manager != null); opt.MapFrom(src => src.userProfileInfoAD.Manager.Cn); })

            //  // Data from ERP
            //.ForPath(dest => dest.UserERP.FullNameEN, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.name.fullName); })
            //.ForPath(dest => dest.UserERP.FullNameAR, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.nameArabic.fullName); })
            //.ForPath(dest => dest.UserERP.NationalId, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.nationalId); })
            //.ForPath(dest => dest.UserERP.SalutationEN, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.salutation.name); })
            //.ForPath(dest => dest.UserERP.SalutationAR, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.salutation.nameArabic); })
            //.ForPath(dest => dest.UserERP.MaritalStatusEN, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.maritalStatus.name); })
            //.ForPath(dest => dest.UserERP.MaritalStatusAR, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.maritalStatus.nameArabic); })
            //.ForPath(dest => dest.UserERP.Gender, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.gender); })
            //.ForPath(dest => dest.UserERP.NationalityCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.nationality.code); })
            //.ForPath(dest => dest.UserERP.Nationality, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.nationality.country); })
            //.ForPath(dest => dest.UserERP.LangCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.NativePreferredLang.code); })
            //.ForPath(dest => dest.UserERP.SecondNationality, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null && s.Source.UserProfileInfoERP.data.genericProfile.personalInfo.secondNationality != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.secondNationality.country); })
            //.ForPath(dest => dest.UserERP.LangName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.NativePreferredLang.name); })
            //.ForPath(dest => dest.UserERP.ReligionEN, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null && s.Source.UserProfileInfoERP.data.genericProfile.personalInfo.religion != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.religion.name); })
            //.ForPath(dest => dest.UserERP.ReligionAR, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null && s.Source.UserProfileInfoERP.data.genericProfile.personalInfo.religion != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.religion.nameArabic); })
            //.ForPath(dest => dest.UserERP.EmailAddress, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.contactInfo.email); })
            //.ForPath(dest => dest.UserERP.EmployeeId, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.personalInfo.userId); })
            //.ForPath(dest => dest.UserERP.EmployeeMobileNum, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.contactInfo.mobile); })
            //.ForPath(dest => dest.UserERP.IsFulltimeEmployee, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.isFulltimeEmployee); })
            //.ForPath(dest => dest.UserERP.EmployeeStatusCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.employeeStatus.code); })
            //.ForPath(dest => dest.UserERP.EmployeeStatusName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.employeeStatus.name); })
            //.ForPath(dest => dest.UserERP.LocationCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.location.code); })
            //.ForPath(dest => dest.UserERP.LocationName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.location.name); })
            //.ForPath(dest => dest.UserERP.PayScaleLevel, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.payScaleLevel); })
            //.ForPath(dest => dest.UserERP.HireDate, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.hireDate); })
            //.ForPath(dest => dest.UserERP.PositionEN, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.position.name); })
            //.ForPath(dest => dest.UserERP.PositionAR, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.position.nameArabic); })
            //.ForPath(dest => dest.UserERP.DepartmentCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.department.code); })
            //.ForPath(dest => dest.UserERP.DepartmentName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.department.name); })
            //.ForPath(dest => dest.UserERP.DivisionCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.division.code); })
            //.ForPath(dest => dest.UserERP.DivisionName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.division.name); })
            //.ForPath(dest => dest.UserERP.BusinessUnitCode, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.businessUnit.code); })
            //.ForPath(dest => dest.UserERP.BusinessUnitName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.jobInfo.businessUnit.name); })
            //.ForPath(dest => dest.UserERP.LineMangerEmail, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.managerInfo.email); })
            //.ForPath(dest => dest.UserERP.LineManagerFullName, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.managerInfo.name); })
            //.ForPath(dest => dest.UserERP.LineManagerEmployeeId, opt => { opt.Condition(s => s.Source.UserProfileInfoERP != null && s.Source.UserProfileInfoERP.data != null); opt.MapFrom(src => src.UserProfileInfoERP.data.genericProfile.managerInfo.userId); })


            // .ReverseMap();


            CreateMap<Domain.DTO.UserDetails.UserProfileDto, EmployeeInfoDto>()
                .ForPath(dest => dest.UserProfileInfoAd.Cn, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.FullNameEN);
                })
                .ForPath(dest => dest.UserProfileInfoAd.GivenName, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.FullNameAR);
                })
                .ForPath(dest => dest.UserProfileInfoAd.EmployeeId, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.NationalId);
                })
                .ForPath(dest => dest.UserProfileInfoAd.UserType, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.Gender);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Mail, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.EmailAddress);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Phone, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.EmployeeMobileNum);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Company, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.LocationName);
                })
                .ForPath(dest => dest.UserProfileInfoAd.JobTitle, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.PositionEN);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Department, opt =>
                {
                    opt.Condition(s => s.Destination.UserProfileInfoAd != null);
                    opt.MapFrom(src => src.UserAD.DepartmentName);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Manager.Mail, opt =>
                {
                    opt.Condition(s =>
                        s.Destination.UserProfileInfoAd != null && s.Destination.UserProfileInfoAd.Manager != null);
                    opt.MapFrom(src => src.UserAD.LineMangerEmail);
                })
                .ForPath(dest => dest.UserProfileInfoAd.Manager.Cn, opt =>
                {
                    opt.Condition(s =>
                        s.Destination.UserProfileInfoAd != null && s.Destination.UserProfileInfoAd.Manager != null);
                    opt.MapFrom(src => src.UserAD.LineManagerFullName);
                })
                .ReverseMap();

            //map profile dto to employee dto
            CreateMap<FullProfileDto, EmployeeDetailsDto>()
                .ForPath(dest => dest.PersonalInfo.Email, opt => opt.MapFrom(src => src.EmailAddress))
                .ForPath(dest => dest.PersonalInfo.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForPath(dest => dest.PersonalInfo.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForPath(dest => dest.PersonalInfo.PersonId, opt => opt.MapFrom(src => src.PersonId))
                .ForPath(dest => dest.PersonalInfo.EmployeeNumber, opt => opt.MapFrom(src => src.EmployeeNumber))
                .ForPath(dest => dest.EmploymentInfo.Grade, opt => opt.MapFrom(src => src.JobAssignment.Grade))
                .ReverseMap();

            CreateMap<FullProfileDto, CacheEmployeeDto>()
                .ForMember(dest => dest.CreatedByEmail, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.BusinessGroup,
                    opt => opt.MapFrom(src => src.JobAssignment.BusinessGroupName ?? ""))
                .ForMember(dest => dest.CreatedByNameAr,
                    opt => opt.MapFrom(src =>
                        src.FirstArabicName + " " + src.SecondArabicName + " " + src.LastArabicName))
                .ForMember(dest => dest.CreatedByNameEn,
                    opt => opt.MapFrom(src => src.FirstName + " " + src.SecondName + " " + src.LastName))
                .ForMember(dest => dest.CreatedByEmpId, opt => opt.MapFrom(src => src.PersonId))
                .ForMember(dest => dest.CreatedByEmployeeNumber, opt => opt.MapFrom(src => src.EmployeeNumber))
                .ForMember(dest => dest.CreatedByPersonId, opt => opt.MapFrom(src => src.PersonId))
                .ForPath(dest => dest.CreatedByJobTitleAr,
                    opt => opt.MapFrom(src => src.JobAssignment.PositionAr ?? src.JobAssignment.Position))
                .ForPath(dest => dest.CreatedByJobTitleEn, opt => opt.MapFrom(src => src.JobAssignment.Position))
                .ForPath(dest => dest.CreatedByDepartmentNameEn,
                    opt => opt.MapFrom(src => src.JobAssignment.DepartmentName))
                .ForPath(dest => dest.CreatedByDepartmentNameAr,
                    opt => opt.MapFrom(src => src.JobAssignment.DepartmentNameAr ?? src.JobAssignment.DepartmentName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => Regex.GetUserId(src.EmailAddress)))
                .ForMember(dest => dest.PersonType, opt => opt.MapFrom(src => src.PersonType))
                .ForMember(dest => dest.EmployeeCategory, opt => opt.MapFrom(src => src.EmployeeCategory))
                .ForPath(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.PhoneNumber[0].PhoneNumber))
                .ReverseMap();

            CreateMap<FullProfileDto, UserDataKeysDto>()
                .ForPath(dest => dest.GenderCode, opt => opt.MapFrom(src => src.GenderCode))
                .ForPath(dest => dest.Nationality,
                    opt => opt.MapFrom(src => src.Nationality.ToLower() == "saudi" ? src.Nationality : "NONSAUDI"))
                .ForPath(dest => dest.BusinessGroupId, opt => opt.MapFrom(src => src.JobAssignment.BusinessGroupId))
                .ForPath(dest => dest.Grade,
                    opt => opt.MapFrom(src => src.JobAssignment.Grade.Replace("+", "").Replace("-", "")))
                .ForPath(dest => dest.Level, opt => opt.MapFrom(src => src.JobAssignment.Level))
                .ForPath(dest => dest.PersonType, opt => opt.MapFrom(src => src.PersonType))
                .ForPath(dest => dest.EmployeeCategoryId,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.EmployeeCategoryId) ? "empty" : src.EmployeeCategoryId))
                .ReverseMap();

            CreateMap<FullProfileDto, User>();
        }
    }
}