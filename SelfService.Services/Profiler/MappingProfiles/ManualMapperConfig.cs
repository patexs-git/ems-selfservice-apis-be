using SelfService.Domain.DTO.UserDetails;
using SelfService.Integration.Repositories.UserRepository.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public class ManualMapperConfig
    {
        private const string Gazt = "gazt";
        private const string Ga = "ga";
        private const string ZATCA = "zatca";
        public static UserProfileDto UserProfile(EmployeeInfoDto employeeInfo)
        {
            UserProfileDto userProfile = new UserProfileDto { UserAD = new UserADDto(), UserERP = new UserERPDto() };
            // Data From AD
            userProfile.UserAD.FullNameEN = employeeInfo?.UserProfileInfoAd?.Cn;
            userProfile.UserAD.FullNameAR = employeeInfo?.UserProfileInfoAd?.GivenName;
            userProfile.UserAD.NationalId = employeeInfo?.UserProfileInfoAd?.EmployeeId;
            userProfile.UserAD.Gender = employeeInfo?.UserProfileInfoAd?.UserType;
            userProfile.UserAD.EmailAddress = employeeInfo?.UserProfileInfoAd?.Mail;
            userProfile.UserAD.EmployeeMobileNum = employeeInfo?.UserProfileInfoAd?.Phone;
            userProfile.UserAD.LocationName = employeeInfo?.UserProfileInfoAd?.Company;
            userProfile.UserAD.PositionEN = employeeInfo?.UserProfileInfoAd?.JobTitle;
            userProfile.UserAD.DepartmentName = employeeInfo?.UserProfileInfoAd?.Department;
            userProfile.UserAD.LineMangerEmail = employeeInfo?.UserProfileInfoAd?.Manager?.Mail;
            userProfile.UserAD.LineManagerFullName = employeeInfo?.UserProfileInfoAd?.Manager?.Cn;
            userProfile.UserAD.Domain = employeeInfo?.Domain;
            // Return Employee Info From ERP Based On Domain
             var domain = employeeInfo?.Domain ?? ZATCA;
            if (employeeInfo?.PersonId != null /*&& domain.ToLower() != Ga*/)
            {
                //userProfile.UserERP.FullNameEN = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.fullName ??
                //    employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.first + " " + employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.middle + " " + employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.third + " " + employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.last;
                //userProfile.UserERP.FullNameAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nameArabic?.fullName;
                userProfile.UserERP.FullNameEN =  employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.first + " " +  employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.last;
                userProfile.UserERP.FullNameAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nameArabic?.first + " " + employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nameArabic?.last;
                userProfile.UserERP.NationalId = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nationalId;
                userProfile.UserERP.SalutationEN = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.salutation?.name;
                userProfile.UserERP.SalutationAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.salutation?.nameArabic;
                userProfile.UserERP.MaritalStatusEN = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.maritalStatus?.name;
                userProfile.UserERP.MaritalStatusAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.maritalStatus?.nameArabic;
                userProfile.UserERP.Gender = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.gender;
                userProfile.UserERP.NationalityCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nationality?.code;
                userProfile.UserERP.Nationality = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nationality?.country;
                userProfile.UserERP.LangCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.NativePreferredLang?.code;
                userProfile.UserERP.SecondNationality = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.secondNationality?.country;
                userProfile.UserERP.LangName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.NativePreferredLang?.name;
                userProfile.UserERP.ReligionEN = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.religion?.name;
                userProfile.UserERP.ReligionAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.religion?.nameArabic;
                userProfile.UserERP.EmployeeId = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.userId;
                userProfile.UserERP.EmailAddress = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.contactInfo?.email;
                userProfile.UserERP.EmployeeMobileNum = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.contactInfo?.mobile;
                userProfile.UserERP.IsFulltimeEmployee = employeeInfo.UserProfileInfoErp?.data.genericProfile.jobInfo?.isFulltimeEmployee ?? false;
                userProfile.UserERP.EmployeeStatusCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeStatus?.code;
                userProfile.UserERP.EmployeeStatusName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeStatus?.name;
                userProfile.UserERP.LocationCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.code;
                userProfile.UserERP.LocationName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.location?.name;
                userProfile.UserERP.PayScaleLevel = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.payScaleLevel;
                userProfile.UserERP.HireDate = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.hireDate;
                userProfile.UserERP.PositionEN = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.name;
                userProfile.UserERP.PositionAR = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic;
                userProfile.UserERP.DepartmentCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.code;
                userProfile.UserERP.DepartmentName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name;
                userProfile.UserERP.DivisionCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.code;
                userProfile.UserERP.DivisionName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.division?.name;
                userProfile.UserERP.BusinessUnitCode = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.businessUnit?.code;
                userProfile.UserERP.BusinessUnitName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.businessUnit?.name;
                userProfile.UserERP.LineMangerEmail = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.managerInfo?.email;
                userProfile.UserERP.LineManagerFullName = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.managerInfo?.name;
                userProfile.UserERP.LineManagerEmployeeId = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.managerInfo?.userId;
                userProfile.UserERP.EmployeeClass = employeeInfo?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeClass;
                userProfile.UserERP.ERPEmployeeId = employeeInfo?.ERPEmployeeId;

                // return userProfile;
            }
            //if (employeeInfo?.EmployeeId != null && domain.ToLower() == Ga)
            //{
            //    userProfile.UserERP.FullNameEN = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.fullName;
            //    userProfile.UserERP.FullNameAR = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.fullName;
            //    userProfile.UserERP.NationalId = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.nationalId;
            //    userProfile.UserERP.MaritalStatusEN = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.maritalStatus;
            //    userProfile.UserERP.MaritalStatusAR = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.maritalStatus;
            //    userProfile.UserERP.Gender = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.genderName;
            //    userProfile.UserERP.EmployeeId = employeeInfo?.UserProfileInfoAd?.EmployeeId;
            //    userProfile.UserERP.EmailAddress = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.email;
            //    userProfile.UserERP.EmployeeMobileNum = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeePersonalInfo?.mobileNumber;
            //    userProfile.UserERP.HireDate = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.authorityJoiningDate;
            //    userProfile.UserERP.PositionEN = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.jobTitle;
            //    userProfile.UserERP.PositionAR = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.jobTitle;
            //    userProfile.UserERP.DepartmentCode = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.department?.code;
            //    userProfile.UserERP.DepartmentName = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.department?.name;
            //    userProfile.UserERP.DivisionCode = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.region?.code.ToString();
            //    userProfile.UserERP.DivisionName = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.region?.name;
            //    userProfile.UserERP.LineManagerFullName = employeeInfo?.UserProfileCustomInfoERP?.data?.genericProfile?.employeeJobInformation?.employeeSupervisor;

            //    return userProfile;
            //}

            else
            {
                userProfile.UserERP = new UserERPDto();
            }

            return userProfile;
        }
    }
}
