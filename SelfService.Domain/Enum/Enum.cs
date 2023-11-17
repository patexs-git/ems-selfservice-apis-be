using System;
using System.Text.Json.Serialization;

namespace SelfService.Domain.Enum
{
    public enum StorageType
    {
        LocalStorage,
        BlobStorage
    }

    public enum Status
    {
        New = 1,
        InProgress = 2,
        UnderReview,
        Completed = 4,
        Rejected = 5,
        Approved,
        AutoRejected,
        AutoApproved,
        Closed,
        Cancelled,
        Pending = 11,
        Withdrawn,
        PartiallyCompleted,
        SentBack,
        Posted = 15,
        Requested = 18,
    }
    

    public static class Action
    {
        public static string PartiallyCompleted = "PARTIALLY_COMPLETED";
        public static string Reopen = "REOPEN";
        public static string Updated = "UPDATED";
        public static string SendBack = "SENDBACK";
        public static string Send = "SEND";
        public static string SlaBreach = "SLA_BREACH";
        public static string WebReject = "WEB_REJECT";
        public static string ApproveWithoutData = "APPROVE_NO_DATA";
        public static string AutoApprove = "AUTO_APPROVE";
        public static string Escalation = "ESCALATED";
        public static string Reject = "REJECT";
        public static string Cancel = "CANCEL";
        public static string Refund = "REFUND";
        public static string CompleteWithoutData = "COMPLETE_NO_DATA";
        public static string Approve = "APPROVE";
        public static string Close = "CLOSE";
        public static string SystemMessage = "SYSTEM_MESSAGE";
        public static string AutoReject = "AUTO_REJECT";
        public static string WebApprove = "WEB_APPROVE";
        public static string CompleteWithData = "COMPLETE";
        public static string CardPrint = "CONFIRM";
        public static string Withdraw = "WITHDRAW";
        public static string HighRisk = "HIGHRISK";
        public static string LowRisk = "LOWRISK";
        public static string NeedMoreInfo = "NEED_MORE_INFO";
        public static string FillData = "FILL_DATA";
        public static string Clear = "CLEAR";
        public static string NotClear = "NOT_CLEAR";
        public static string Handover = "HANDOVER";
        public static string SendBackToRecruiter = "SENDBACK_TO_RECRUITER";
        public static string Publish = "PUBLISH";
        public static string RePublish = "REPUBLISH";
    }

    public static class StatusCode
    {
        public static string New = "NEW";
        public static string InProgress = "IN_PROGRESS";
        public static string UnderReview = "UNDER_REVIEW";
        public static string Completed = "COMPLETED";
        public static string Rejected = "REJECTED";
        public static string Approved = "APPROVED";
        public static string AutoReject = "AUTO_REJECTED";
        public static string AutoApproved = "AUTO_APPROVED";
        public static string Closed = "CLOSED";
        public static string Cancelled = "CANCELLED";
        public static string Pending = "PENDING";
        public static string Withdrawn = "WITHDRAWN";
        public static string SentBack = "SENDBACK";
    }

    public static class PendingOn
    {
        public static string Requester = "REQUESTER";
        public static string None = "NONE";
        public static string EMSMobilityDirector = "EMSMobilityDirector";
        public static string EMSMobilityTeam = "EMSMobilityTeam";
        public static string EMSMedicalInsurance = "EMSMedicalInsurance";
        public static string EMSSpecialCircumstancesGroup = "EMSSpecialCircumstancesGroup";
        public static string EMSHRBusinessPartner = "EMSHRBusinessPartner";
        public static string EMSCompensation = "EMSCompensation";
        public static string EMSPayroll = "EMSPayroll"; 
        public static string EMSGMTalentManagementAndPerformance = "EMSGMTalentManagementAndPerformance";
        public static string EMSDeputyGovernorHR = "EMSDeputyGovernorHR";
        public static string Governor = "GOVERNOR";
        public static string MANAGER = "MANAGER";
        public static string DIRECTMANAGER = "DM";
        public static string InterviewPanel = "InterviewPanel";
        public static string ZatcaAcademy = "ZatcaAcademy";
        public static string Recruiter = "Recruiter";
        public static string HiringManager = "HiringManager";
        public static string SecurityUnit = "SecurityUnit";
        public static string Employee = "EMPLOYEE";
        public static string DeputyGovernorOfHiringManager = "DeputyGovernorOfHiringManager";
        public static string GMOfHiringManager = "GMOfHiringManager";
        public static string EMSCompensationTeamManager = "EMSCompensationTeamManager";
        public static string EMSHRBusinessPartnerGM = "EMSHRBusinessPartnerGM";
        public static string ODTeam = "ODTeam";
        public static string EMSODTeam = " EMSODTeam";
        public static string EMSODDirector = "EMSODDirector";
        public static string HRBPDirector = "HRBPDirector";
        public static string EMSCompensationDirector = "EMSCompensationDirector";
        public static string DeputyGovernorOfCurrentSector = "DeputyGovernorOfCurrentSector";
        public static string DeputyGovernorOfNewSector = "DeputyGovernorOfNewSector";
        public static string DeputyGovernorHCDepartment = "DeputyGovernorHCDepartment";
        public static string EMSHRBusinessPartnerDirector = "EMSHRBusinessPartnerDirector";
        public static string EMSGoverner = "EMSGoverner";
        public static string HCDeputyGovernor = "HCDeputyGovernor";
        public static string LineManager = "LineManager";
        public static string FutureManager = "FutureManager";
        public static string ManagerOfFutureManager = "ManagerOfFutureManager";
        public static string PortManager = "PortManager";
        public static string EMSFutureManagerGMBU = "EMSFutureManagerGMBU";
        public static string EMSDeputyViceGovernorBusiness = "EMSDeputyViceGovernorBusiness";
        public static string EMSSecondManager = "EMSSecondManager";
        public static string EMSSecondManagerN2 = "EMSSecondManagerN2";
        public static string EMSSecondManagerN3 = "EMSSecondManagerN3";
        public static string EMSFutureManagerGMBUN1 = "EMSFutureManagerGMBUN1";
        public static string EMSFutureManagerGMBUN2 = "EMSFutureManagerGMBUN2";
        public static string EMSFutureManagerGMBUN3 = "EMSFutureManagerGMBUN3";
        public static string EMSHRAdmin = "EMSHRAdmin";
        public static string HRBPTeam = "HRBPTeam";
        public static string EMSDeputyGovernerCurrentSector = "EMSDeputyGovernerCurrentSector";
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobType
    {

        Temporary = 1,
        Regular = 2


    }

    public enum VacancyStatus
    {

        New = 1,
        Reject = 2,
        Submited=3

    }
    //public enum VacancyPostingStatus
    //{
    //    FirstTime = 1,
    //    Repeated = 2,
    //}
    public enum SortType
    {
        ASC,
        DESC
    }
    public enum CompensationConfigs
    {
        LocationCode = 1,
        LocationName = 2,
        PositionCode=3,
        PositionName = 4,
        Percentage = 5,
        MinSalary=6,
        MaxsSlary=7,
        Longitude=8,
        Latitude=9
    }
    public class PendingOnVacancyLiveDashboard
    {
        public const string Recruiter = "Recruiter";       
        public const string ZatcaAcademy = "ZatcaAcademy";
        public const string SecurityUnit = "SecurityUnit";
        public const string EMSCompensation = "EMSCompensation";
        public const string EMSGMTalentManagementAndPerformance = "EMSGMTalentManagementAndPerformance";
        public const string EMSDeputyGovernorHR = "EMSDeputyGovernorHR";

        public const string HiringManager = "HiringManager";
        public const string GMOfHiringManager = "GMOfHiringManager";
        public const string DeputyGovernorOfHiringManager = "DeputyGovernorOfHiringManager";
        public const string EMSCompensationTeamManager = "EMSCompensationTeamManager";
        public const string Governor = "GOVERNOR";
        public const string HRBP = "HRBP";
        public const string HRBPTeam = "HRBPTeam";
        public const string EMSGoverner = "EMSGoverner";
        public const string EMSHRBusinessPartner = "EMSHRBusinessPartner";
    }
    public enum FillingCandidateStatus
    {
        BpmFaild = 1,
        NotFoundCandidates = 2,
        CandidatePreparing = 3,
        CandidateReady = 4,
        CandidateSubmiteFiald = 5
    }
    public enum AuditTable
    {
        Event_SelfService = 1,
        Event_UserManager = 2,
        Event_CMS = 3,
        Event_BussinesService = 4,
        Event_FileManager = 5
    }

}
