using System;
using System.ComponentModel;
using System.Reflection;

namespace Youxel.Dtos
{

    public enum Language
    {
        En = 0,
        Ar = 1
    }

    public enum PlatformCode
    {
        Web = 0,
        Ios = 1,
        Android = 2
    }
    public enum SuggestionStatus
    {
        [Description("Vote-ended")]
        VoteEnded = 0,
        [Description("In_Voting")]
        InVoting = 1

    }
    public enum OrganizationCategory
    {
        [Description("Management Team")]
        ManagementTeam = 1,
        [Description("Board Memebers")]
        BoardMembers = 2

    }
    public enum OrganizationLevel
    {
        [Description("High level")]
        HighLevel = 1,
        [Description("Low level")]
        LowLevel = 2

    }



    public enum RecognitionLevel
    {
        [Description("gm")]
        GM = 13,
        [Description("ceo")]
        CEO = 15,
        [Description("vp")]
        VP = 14
    }

    public enum RequestActivityType
    {
        SubmitRequest = 1,
        Comment = 2,
        TakeAction = 3,
        ChangeStatus = 4,
        UploadAttachment = 5,
    }
    public enum TaskActions
    {
        Approve = 1,
        Reject = 2,
    }

    public enum Status
    {
        New = 1,
        InProgress = 2,
        UnderReview = 3,
        Completed = 4,
        Rejected = 5,
        Approved = 6,
        AutoRejected = 7,
        AutoApproved = 8,
        RequestReceived = 9,
        DraftProcess = 10,
        UnderSignOff = 11,
        SignedOff = 12,
        Published = 13,
        PendingWithStc = 14,
        InVoting = 15,
        Pending = 16

    }
   
    public enum StatusParent
    {

        InProgress = 2,
        Completed = 4,
        Rejected = 5,


    }


    public enum ServiceDetailTap
    {
        Details = 1,
        Requests = 2,
        VisibilityManagement = 3,
        ListOfValues = 4
    }

    public enum Options
    {
        All = 1,
        Employee = 2,
        Service = 3
    }


    public enum OrderingType
    {
        Descending,
        Ascending
    }

}