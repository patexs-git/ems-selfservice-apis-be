namespace SelfService.Entities.Enum
{

    public enum System
    {
        Diwan = 1,
        Makoum = 2,
        Bpm = 3
    }

    public enum VisibilityManagementEnum
    {
        ErpSystem,
        Gender,
        Grade,
        Nationality,
        Employee,
        Domain,
        API,
        BlackList,
        WhiteList
    }

    public enum StatusParent
    {

        Pending = 11,
        Approved = 6,
        Rejected = 5,
    }

    public enum SavingDeductionActionStatus
    {

        Pending = 11,
        Approved = 6,
        Rejected = 5,
        AutoRejected = 7
    }

    public enum SavingDeductionRequestType
    {
        New = 1,
        UpdateTheRationPercentage = 2,
        TemporaryStop = 3,
        Withdraw = 4,
        ContinueTheProgram = 5
    }
    public enum MasterRequestStatus
    {
        Active = 1,
        TemporaryStop = 2,
        Withdraw = 3
    }
    public enum SavingSubmitStatus
    {

        CanSubmit = 1,
        PedingRequestLock = 2,
        TempStopFreezingOn = 3,
        WithDrawFreezingOn = 4,
        Locked = 5,
        LowRating = 6,
        ContinueFreezingOn=7,
        UpdateRatioFreezingOn=8
    }
    public enum UpdateRatioTempStopSubmitStatus
    {

        CanSubmit = 1,
        FirstYearLock = 2,
        ExistRequestInYearLock = 3,
        NoActiveRequst=4,
        Freezed=5
    }

    public enum RecruiterMode
    {
        Screening = 0,
        SettingInterview = 1
    }

    public enum Gender
    {
        female = 0,
        male = 1
    }
    public enum OnBehalfType
    {
        IT = 1,
        GSTC
    }

    public enum RotationStatus
    {
        UnderProcessing = 0,
        Failed = 1,
        Compeleted = 2
    }
}
