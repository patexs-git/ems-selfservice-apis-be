using SelfService.Domain.Enum;

namespace SelfService.Services.Services.AdminDashboard.Enum
{
    public static class CondSpecialCaseType //from list of values
    {
        public static string Medical = "CT-V-1";
        public static string Social = "CT-V-2";
    }

    public static class MedicalRiskStatus //CategoryKey value with the same value of action code
    {
        public static string HighRisk = Action.HighRisk;
        public static string LowRisk = Action.LowRisk;
    }
}
