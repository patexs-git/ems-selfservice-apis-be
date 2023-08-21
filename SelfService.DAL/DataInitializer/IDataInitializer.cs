using System.Collections.Generic;
using SelfService.Entities.Entities;

namespace SelfService.DAL.DataInitializer
{
    public interface IDataInitializer
    {
        List<RequestStatus> SeedStatuses();
        List<JobStatus> SeedJobStatuses();
        
        List<Action> SeedActions();
        List<RequestActivityType> SeedRequestActivityTypes();
        List<Category> SeedCategories();
        List<RequestPendingOn> SeedRequestPendingOns();
        List<Entities.Entities.ServiceType> SeedServiceTypes();
        List<VisibilityManagement> SeedVisibilityManagements();
        List<ServiceCategory> SeedServiceCategories();
        List<ConsoleService> SeedConsoleServices();
        List<ConsoleGroup> SeedConsoleGroup();
        List<ConsoleRequest> SeedConsoleRequest();
        List<ConsoleServiceGroup> SeedConsoleServiceGroup();

        List<ScoringEngineConfigurations> SeedScoreEngineConfig();
        List<TieBreakCriteriaConfigurations> SeedTieBreakConfig();
        List<InterviewAssessmentWeightageConfigurations> SeedInterviewAssessmentWeightageConfig();
        List<GeneralSettingsConfigurations> SeedGeneralSettingsConfig();
        List<InterviewEvaluationTemplateConfigurations> SeedInterviewTempConfig();
        List<ParamAppliedDuringSmartMatchJobConfigurations> SeedParamAppliedDuringSmartMatchJobConfig();
        List<SmartJobMatchingNotificationsConfigurations> SeedSmartJobMatchingNotificationsConfig();
        List<SLARequirementsConfigurations> SeedSLARequirementsConfig();
        List<TemporaryAssignmentConfiguration> SeedTemporaryAssignmentConfiguration();
        //List<GeneralConfiguration> SeedGeneralConfiguration();
        List<EMSGeneralConfiguration> SeedEMSGeneralConfiguration();
        List<EMSMobilityEngineConfiguration> SeedMobilityEngineConfiguration();
        List<EMSMobilityIndexConfiguration> SeedEMSMobilityIndexConfiguration();
        List<EMSService> SeedEMSServices();
        List<EMSGroup> SeedEMSGroups();
        List<EMSServiceGroup> SeedEMSServiceGroups();
    }
}
