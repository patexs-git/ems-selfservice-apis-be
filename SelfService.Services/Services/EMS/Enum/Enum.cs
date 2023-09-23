namespace SelfService.Services.Services.EMS.Enum
{
    enum ServiceRequestPrefix
    {
        TRFSCS,//TransferRequestForSpecialCircumstancesService
        IVM,//InternalJobVacancyRequest
        JVA,//JobVacancyApplication
        EMSJR,//RotationRequest
    }
    public static class SpecialTransferRequestRoleLevels
    {
        public static string Mobility = "1";

        public static string MedicalInsurance = "2";

        public static string SpecialCircumstancesComittee = "3";

        public static string HRBusinessPartner = "4";

        public static string Compensation = "5";

        public static string Payroll = "6";

        public static string MobilityDirector = "7";

        public static string GMTalentManagementAndPerformance = "8";

        public static string DeputyGovernorHR = "9";

        public static string Governor = "10";
    }
    public static class SpecialTransferRequestAdditinalFromCodes
    {
        public static string HishRisk = "HIGHRISK";

        public static string FillData = "FILLDATA";
    }

    public static class JobVacancyRequestRoleLevels
    {
        public static string HRBP = "1";
        public static string EMSSystem = "2";
        public static string Recruiter = "4";
        public static string HiringManager = "5";
        public static string GeneralManager = "6";
        public static string DeputyGovernor = "7";
        public static string EmployeeSecurity = "8";
        public static string SecurityTeamClearance = "9";
        public static string Compensation = "10";
        public static string CompensationManager = "11";
        public static string GMTalent = "12";
        public static string DeputyGovernorHC = "13";
        public static string Governor = "14";
    }

    public static class JobVacancyApplicationRequestRoleLevels
    {
        public static string CurrentManager = "3";
        public static string RecruiterScreening = "4.1";
        public static string RecruiterSettingInterview = "4.2";
        public static string EvaluateEmployee = "4.3";//For Evaluation Committee & HR
        public static string AssessmentUpload = "4.4";//For Zatca Academy
    }
}
