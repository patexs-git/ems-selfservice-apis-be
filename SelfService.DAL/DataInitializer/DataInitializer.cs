using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using SelfService.DAL.Migrations;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.DAL.DataInitializer
{
    public class DataInitializer : IDataInitializer
    {
        public List<RequestStatus> SeedStatuses()
        {
            return new List<RequestStatus>
            {
                new RequestStatus
                {
                    Id = 1,
                    NameAr = "جديد",
                    NameEn = "New",
                    StatusColor = "GRAY",
                    StatusCode = "NEW"
                },
                new RequestStatus
                {
                    Id = 2,
                    NameAr = "قيد التنفيذ",
                    NameEn = "In Progress",
                    StatusColor = "ORANGE",
                    StatusCode = "IN_PROGRESS"
                },
                new RequestStatus
                {
                    Id = 3,
                    NameAr = "تحت المراجعة",
                    NameEn = "Under Review",
                    StatusColor = "ORANGE",
                    StatusCode = "UNDER_REVIEW"
                },
                new RequestStatus
                {
                    Id = 4,
                    NameAr = "تم الانهاء",
                    NameEn = "Completed",
                    StatusColor = "GREEN",
                    StatusCode = "COMPLETED"
                },
                new RequestStatus
                {
                    Id = 5,
                    NameAr = "تم الرفض",
                    NameEn = "Rejected",
                    StatusColor = "RED",
                    StatusCode = "REJECTED"
                },
                new RequestStatus
                {
                    Id = 6,
                    NameAr = "تم القبول",
                    NameEn = "Approved",
                    StatusColor = "GREEN",
                    StatusCode = "APPROVED"
                },
                new RequestStatus
                {
                    Id = 7,
                    NameAr = "تم الرفض التلقائي",
                    NameEn = "Auto Rejected",
                    StatusColor = "RED",
                    StatusCode = "AUTO_REJECTED"
                },
                new RequestStatus
                {
                    Id = 8,
                    NameAr = "تم القبول التلقائي",
                    NameEn = "Auto Approved",
                    StatusColor = "GREEN",
                    StatusCode = "AUTO_APPROVED"
                },
                new RequestStatus
                {
                    Id = 9,
                    NameAr = "مغلقة",
                    NameEn = "Closed",
                    StatusColor = "GRAY",
                    StatusCode = "CLOSED"
                },
                new RequestStatus
                {
                    Id = 10,
                    NameAr = "ملغى",
                    NameEn = "Cancelled",
                    StatusColor = "GRAY",
                    StatusCode = "CANCELLED"
                },
                new RequestStatus
                {
                    Id = 11,
                    NameAr = "قيد الإنتظار",
                    NameEn = "Pending",
                    StatusColor = "ORANGE",
                    StatusCode = "PENDING"
                },
                new RequestStatus
                {
                    Id = 12,
                    NameAr = "مٌلغى",
                    NameEn = "Withdrawn",
                    StatusColor = "GRAY",
                    StatusCode = "WITHDRAWN"
                },
                new RequestStatus
                {
                    Id = 13,
                    NameAr = "مكتمل جزئياً",
                    NameEn = "Partially Completed",
                    StatusColor = "GREEN",
                    StatusCode = "PARTIALLY_COMPLETED"
                },
                new RequestStatus
                {
                    Id = 14,
                    NameAr = "تم إعادته",
                    NameEn = "Sent Back",
                    StatusColor = "ORANGE",
                    StatusCode = "SENDBACK"
                },
                new RequestStatus
                {
                    Id = 15,
                    NameAr = "تم إعادت إرساله",
                    NameEn = "Re-Submited",
                    StatusColor = "ORANGE",
                    StatusCode = "RESUBMITED"
                },
                  new RequestStatus
                {
                    Id = 16,
                    NameAr = "تم تعليق الطلب",
                    NameEn = "On Hold",
                    StatusColor = "GRAY",
                    StatusCode = "HOLD"
                },
                  new RequestStatus
                {
                    Id = 17,
                    NameAr = "في انتظار إعادة السيارة",
                    NameEn = "Waiting To Return The Car",
                    StatusColor = "ORANGE",
                    StatusCode = "WATTING_RETURN_CAR"
                },
                 new RequestStatus
                {
                    Id = 18,
                    NameAr = "تحت الطلب",
                    NameEn = "Requested",
                    StatusColor = "ORANGE",
                    StatusCode = "REQUESTED"
                },
                new RequestStatus
                {
                    Id = 19,
                    NameAr = "NotInitiated",
                    NameEn = "NotInitiated",
                    StatusColor = "GRAY",
                    StatusCode = "NotInitiated"
                },
                new RequestStatus
                {
                    Id = 20,
                    NameAr = "Partially Completed",
                    NameEn = "Partially Completed",
                    StatusColor = "GREEN",
                    StatusCode = "PARTIALLY_COMPLETED"
                },
            };
        }




        public List<JobStatus> SeedJobStatuses()
        {
            return new List<JobStatus>
            {
                new JobStatus
                {
                    Id = 1,
                    NameAr = "Open",
                    NameEn = "Open",
                    StatusColor = "GRAY",
                    StatusCode = "Open"
                },

                  new JobStatus
                {
                    Id = 2,
                    NameAr = "Pending",
                    NameEn = "Pending",
                    StatusColor = "GRAY",
                    StatusCode = "Pending"
                },


                    new JobStatus
                {
                    Id = 3,
                    NameAr = "Approval",
                    NameEn = "Approval",
                    StatusColor = "GRAY",
                    StatusCode = "Approval"
                },
                           new JobStatus
                {
                    Id = 4,
                    NameAr = "On hold",
                    NameEn = "On hold",
                    StatusColor = "GRAY",
                    StatusCode = "On_Hold"
                },
                     new JobStatus
                {
                    Id = 5,
                    NameAr = "Filled",
                    NameEn = "Filled",
                    StatusColor = "GRAY",
                    StatusCode = "Filled"
                },

                      new JobStatus
                {
                    Id = 6,
                    NameAr = "Cancelled",
                    NameEn = "Cancelled",
                    StatusColor = "GRAY",
                    StatusCode = "Cancelled"
                },



            };
        }

        public List<Action> SeedActions()
        {
            return new List<Action>
            {
                new Action
                {
                    Id = new Guid("8123b50c-9eda-4aca-8bec-29641d047e9c"),
                    Name = "AutoApprove",
                    LabelAr = "موافقة تلقائية",
                    LabelEn = "AutoApprove",
                    ActionTakenLabelAr = "تمت الموافقة التلقائية",
                    ActionTakenLabelEn = "Auto Approved",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "AUTO_APPROVE",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("febacc20-17cc-449c-ace5-da39545c6438"),
                    Name = "WebApprove",
                    LabelAr = "موافقة",
                    LabelEn = "Approve",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "WEB_APPROVE",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("bd531487-4dd9-4533-9a6b-14ec3115aba0"),
                    Name = "WebReject",
                    LabelAr = "رفض",
                    LabelEn = "رفض",
                    ActionTakenLabelAr = "مرفوض",
                    ActionTakenLabelEn = "Rejected",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "WEB_REJECT",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("77737bda-6f80-4b06-94fe-303963e6655e"),
                    Name = "Reject",
                    LabelAr = "رفض",
                    LabelEn = "Reject",
                    ActionTakenLabelAr = "مرفوض",
                    ActionTakenLabelEn = "Rejected",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REJECT",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("7333610f-30be-4825-b1b3-6fa05c868388"),
                    Name = "Refund",
                    LabelAr = "اعتماد المبلغ",
                    LabelEn = "Refund",
                    ActionTakenLabelAr = "تم اعتماد الملبغ",
                    ActionTakenLabelEn = "Refunded",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "REFUND",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("8550009a-f655-4c77-881d-d5e73d73e934"),
                    Name = "AutoReject",
                    LabelAr = "رفض تلقائي",
                    LabelEn = "AutoReject",
                    ActionTakenLabelAr = "تم الرفض تلقائيا",
                    ActionTakenLabelEn = "Auto Rejected",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "AUTO_REJECT",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("5215fdc7-46ea-472c-a4f1-cd1aac6ab40d"),
                    Name = "SystemMessage",
                    LabelAr = "رسالة من النظام",
                    LabelEn = "SystemMessage",
                    ActionTakenLabelAr = "رسالة من النظام",
                    ActionTakenLabelEn = "Message from the system",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SYSTEM_MESSAGE",
                    StyleCode = "ORANGE",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("284e67a2-49ac-4f83-b46b-2cbab93fb34f"),
                    Name = "Escalation",
                    LabelAr = "تصعيد",
                    LabelEn = "Escalation",
                    ActionTakenLabelAr = "تم  التصعيد",
                    ActionTakenLabelEn = "Escalated",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "ESCALATED",
                    StyleCode = "purple",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("5fe8fa7f-5f62-4fa1-93e3-10d3c1e31d22"),
                    Name = "SLABreach",
                    LabelAr = "SLABreach",
                    LabelEn = "SLABreach",
                    ActionTakenLabelAr = "تعدت الوقت المسموح",
                    ActionTakenLabelEn = "SLA Breached",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SLA_BREACH",
                    StyleCode = "ORANGE",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("8ccb301a-6ec2-4cf2-820b-b3fbda94b5bd"),
                    Name = "Approve",
                    LabelEn = "Approve",
                    LabelAr = "موافقة",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "APPROVE",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("0d4989e1-2b6e-4da5-b6fd-5ef9db592e29"),
                    Name = "Approve",
                    LabelEn = "Approve With AirLine",
                    LabelAr = "موافقة مع حجز التذاكر",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "APPROVE_With_AirLine",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("b257f2a0-77ff-48b9-a671-eed902e4fae4"),
                    Name = "Approve",
                    LabelEn = "Approve",
                    LabelAr = "موافقة",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsAttachmentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "APPROVE_WITH_ATTACHMENT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("df520210-88ea-4d41-8133-641608139e4e"),
                    Name = "CompleteWithData",
                    LabelAr = "تم اخلاء الطرف",
                    LabelEn = "Disclaimer Done",
                    ActionTakenLabelAr = "تم اخلاء الطرف",
                    ActionTakenLabelEn = "Disclaimer Done",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "COMPLETE_WITH_ATTACHMENT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("7c352cb9-ebce-428a-b0a4-fb4490063f74"),
                    Name = "Card Print",
                    LabelAr = "أكتمال الطلب",
                    LabelEn = "Completed",
                    ActionTakenLabelAr = "تم أكتمال الطلب",
                    ActionTakenLabelEn = "Readiness Confirmed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "CONFIRM",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("d8b0d0e3-aac6-4a24-9941-1aabc2564cea"),
                    Name = "ApproveWithoutData",
                    LabelAr = "موافقة",
                    LabelEn = "Approve",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "APPROVE_NO_DATA",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                    Name = "CompleteWithData",
                    LabelAr = "تم إكتمال الطلب",
                    LabelEn = "Complete",
                    ActionTakenLabelAr = "تم إكتمال الطلب",
                    ActionTakenLabelEn = "Completed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "COMPLETE",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("b78822e6-a989-47d8-86a9-e456a3086627"),
                    Name = "CompleteWithoutData",
                    LabelAr = "اكتمل الطلب",
                    LabelEn = "Complete",
                    ActionTakenLabelAr = "اكتمل الطلب",
                    ActionTakenLabelEn = "Completed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "COMPLETE_NO_DATA",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("98b286c1-44c6-424e-87a0-01ac2e1838d9"),
                    Name = "Reopen",
                    LabelAr = "إعادة فتح الطلب",
                    LabelEn = "Reopen",
                    ActionTakenLabelAr = "قام بإعادة فتح الطلب",
                    ActionTakenLabelEn = "Reopened",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REOPEN",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("89375c53-bff0-49d1-ae7d-5b9dfc187239"),
                    Name = "CANCEL",
                    LabelAr = "الغاء الطلب",
                    LabelEn = "Reopen",
                    ActionTakenLabelAr = "تم الغاء الطلب",
                    ActionTakenLabelEn = "Cancelled",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "CANCEL",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("a37bf511-fa29-4dc1-acc4-b62d7fdf63f6"),
                    Name = "Close",
                    LabelAr = "اغلق الطلب",
                    LabelEn = "Close",
                    ActionTakenLabelAr = "تم غلق الطلب",
                    ActionTakenLabelEn = "Closed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "CLOSE",
                    StyleCode = "GRAY",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("0f098953-4b91-4f0f-a71f-4a0b9bb0c263"),
                    Name = "Withdraw",
                    LabelAr = "الغاء الطلب",
                    LabelEn = "Withdraw",
                    ActionTakenLabelAr = "مٌلغى",
                    ActionTakenLabelEn = "Withdrawn",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "WITHDRAW",
                    StyleCode = "GRAY",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("a585c16d-5d98-4da0-a57d-842958ffb7d3"),
                    Name = "Updated",
                    LabelAr = "تم تعديله",
                    LabelEn = "Updated",
                    ActionTakenLabelAr = "تم تعديله",
                    ActionTakenLabelEn = "Updated",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "UPDATED",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                 new Action
                {
                    Id = new Guid("799f0f04-9945-4f63-a43f-feb2dfca6863"),
                    Name = "Publish",
                    LabelAr = "نشر",
                    LabelEn = "Publish",
                    ActionTakenLabelAr = "تم نشر الطلب",
                    ActionTakenLabelEn = "Published",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "PUBLISH",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("944c32e2-f964-4b63-bdfd-0d7994a906a4"),
                    Name = "PARTIALLY COMPLETED",
                    LabelAr = "مكتمل جزئياً",
                    LabelEn = "Partially Completed",
                    ActionTakenLabelAr = "مكتمل جزئياً",
                    ActionTakenLabelEn = "Partially Completed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "PARTIALLY_COMPLETED",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                    Name = "Send Back",
                    LabelAr = "إعادة الطلب",
                    LabelEn = "Send Back",
                    ActionTakenLabelAr = "تم إعادته",
                    ActionTakenLabelEn = "Sent Back",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDBACK",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },
                new Action
                {
                    Id = new Guid("06892786-8483-49a7-b094-db563d67d887"),
                    Name = "Acknowledge",
                    LabelAr = "إقرار",
                    LabelEn = "Acknowledge",
                    ActionTakenLabelAr = "تم إقراره",
                    ActionTakenLabelEn = "Acknowledged",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "ACKNOWLEDGE",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d98e589962"),
                    Name ="Return the request to direct manager to reconfirm the work starting",
                    LabelAr = "إعادة الطلب للمدير المباشر لتأكيد مباشرة العمل",
                    LabelEn ="Return the request to direct manager to reconfirm the work starting",
                    ActionTakenLabelAr = "إعادة الطلب للمدير المباشر لتأكيد مباشرة العمل",
                    ActionTakenLabelEn ="Return the request to direct manager to reconfirm the work starting",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "RECONFIRM",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                    Name ="Work Not Started",
                    LabelAr = "لم تتم مباشرة العمل",
                    LabelEn ="Work Not Started",
                    ActionTakenLabelAr = "لم تتم مباشرة العمل",
                    ActionTakenLabelEn="Work Not Started",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REJECTED_STARTING_WORK",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                    Name ="Work Started",
                    LabelAr = "تم مباشرة العمل",
                    LabelEn ="Work Started",
                    ActionTakenLabelAr = "تم مباشرة العمل",
                    ActionTakenLabelEn ="Work Started",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "APPROVED_STARTING_WORK",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                {
                Id = new Guid("297889ba-5cc7-4e7a-b119-5d8b5090ff2b"),
                Name ="Transfer to security operation",
                LabelAr = "تحويل الطلب إلى العمليات الأمنية",
                LabelEn = "Transfer to security operation",
                ActionTakenLabelAr = "تحويل الطلب إلى العمليات الأمنية",
                ActionTakenLabelEn = "Transfer to security operation",
                IsCommentRequired = false,
                IsFormValidateBeforeExecuteActionRequired = false,
                ActionCode = "TRANSFER",
                StyleCode = "GREEN",
                IsLocalAction = false
            },
                new Action
                {
                    Id = new Guid("3f24f353-938d-4216-bbcd-b2b7d9a700cb"),
                    Name ="Accepted for Hiring",
                    LabelAr = "مقبول للتوظيف",
                    LabelEn = "Accepted for Hiring",
                    ActionTakenLabelAr = "مقبول للتوظيف",
                    ActionTakenLabelEn = "Accepted for Hiring",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "ACCEPTED_FOR_HIRING",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("6b160069-85ae-47b5-8002-7b8b492b2268"),
                    Name ="Not Acceptable",
                    LabelAr = "غير مقبول للتوظيف",
                    LabelEn = "Not Acceptable",
                    ActionTakenLabelAr = "غير مقبول للتوظيف",
                    ActionTakenLabelEn = "Not Acceptable",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "NOT_ACCEPTABLE",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                  new Action
                {
                    Id = new Guid("c4ea8485-0c23-4c43-a7c9-ba5f933207d3"),
                    Name = "Approve",
                    LabelAr = "موافقة",
                    LabelEn = "Approve",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "APPROVE_WITH_COMMENT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                  new Action
                {
                    Id = new Guid("3bdace7e-bd37-4aa1-87e3-828d391b57b6"),
                    Name = "TRANSFER",
                    LabelAr = "نقل",
                    LabelEn = "TRANSFER",
                    ActionTakenLabelAr = "نقل",
                    ActionTakenLabelEn = "TRANSFER ",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "TRANSFERCUSTOM",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                  new Action
                {
                    Id = new Guid("0d515337-d758-4622-86eb-91a21b97452a"),
                    Name = "Assign",
                    LabelAr = "تعيين",
                    LabelEn = "Assign",
                    ActionTakenLabelAr = "تم التعيين",
                    ActionTakenLabelEn = "Assign",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "ASSIGN",
                    StyleCode = "PURPLE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("1912ad22-4409-4044-ae83-8e5aa1392525"),
                    Name ="Inform Employee",
                    LabelAr = "أبلاغ موظف",
                    LabelEn = "Inform Employee",
                    ActionTakenLabelAr = "أبلاغ موظف",
                    ActionTakenLabelEn = "Inform Employee",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "INFORMEMPLOYEE",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("bd095181-94f2-40e5-b22c-15bae57c1859"),
                    Name ="TERMINATE",
                    LabelAr = "إرسال الى المحافظ",
                    LabelEn = "Send to The Governor",
                    ActionTakenLabelAr = "ارسال الى المحافظ",
                    ActionTakenLabelEn = "Send to The Governor",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "TERMINATE",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("1bfeebbb-9312-42bf-9d69-e3e0f4ab1e9e"),
                    Name ="SENDBACK_TO_REQUESTER",
                    LabelAr = "اعادة ارسال لمقدم الطلب",
                    LabelEn = "Send Back To Requester",
                    ActionTakenLabelAr = "اعادة ارسال لمقدم الطلب",
                    ActionTakenLabelEn = "Send Back To Requester",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDBACK_TO_REQUESTER",
                    StyleCode = "PURPLE",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("35d9795b-5baf-4cb4-a1c5-4c2dfcbcf02c"),
                    Name ="Update Policy",
                    LabelAr = "تحديث السياسة",
                    LabelEn = "Update Policy",
                    ActionTakenLabelAr = "تحديث السياسة",
                    ActionTakenLabelEn = "Update Policy",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "UpdatePolicy",
                    StyleCode = "RED",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("861bb792-c05f-4a6e-804f-6f5d41f6b804"),
                    Name ="NeedSupport",
                    LabelAr = "طلب الدعم",
                    LabelEn = "Need Support",
                    ActionTakenLabelAr = "طلب الدعم",
                    ActionTakenLabelEn = "Need Support",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "NEEDSUPPORT",
                    StyleCode = "PURPULE",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("64852798-f5c0-4e25-b9ea-c20bac7b2d5c"),
                    Name ="Resolved",
                    LabelAr = "تم الرد",
                    LabelEn = "Resolved",
                    ActionTakenLabelAr = "تم الرد",
                    ActionTakenLabelEn = "Resolved",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "RESOLVED",
                    StyleCode = "GREEN2",
                    IsLocalAction = false
                },

                new Action
                {
                    Id = new Guid("36d261b5-0f9d-4003-bdc4-66fef0e0ea74"),
                    Name ="Delivered",
                    LabelAr = "تم التسليم",
                    LabelEn = "Delivered",
                    ActionTakenLabelAr = "تم التسليم",
                    ActionTakenLabelEn = "Delivered",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "DELIVERED",
                    StyleCode = "GREEN2",
                    IsLocalAction = false
                },

                new Action{
                    Id= new Guid("a2885e7e-c53b-4014-bb5a-fd07fdf26a95"),
                    Name = "Send",
                    LabelAr = "إرسال",
                    LabelEn = "Send",
                    ActionTakenLabelAr = "إرسال",
                    ActionTakenLabelEn = "Send",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN2",
                    IsLocalAction = false,
                    ActionCode = "SEND"
                },

                new Action{
                    Id = new Guid("11f78418-4c36-425b-82d8-4aaf3e3d3612"),
                    Name = "Cancel Request",
                    LabelAr = "إلغاء الطلب",
                    LabelEn = "Cancel Request",
                    ActionTakenLabelAr = "إلغاء الطلب",
                    ActionTakenLabelEn = "Cancel Request",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN2",
                    IsLocalAction = false,
                    ActionCode = "CANCEL_REQUEST",
                },
                new Action{
                    Id = new Guid("683de6f1-3a70-4887-94cb-e96f9f8c23e8"),
                    Name = "Send Updated Information",
                    LabelAr = "إرسال البيانات الحديثة",
                    LabelEn = "Send Updated Information",
                    ActionTakenLabelAr = "إرسال البيانات الحديثة",
                    ActionTakenLabelEn = "Send Updated Information",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN2",
                    IsLocalAction = false,
                    ActionCode = "SEND_UPDATED_INFO"
                },
                new Action{
                    Id = new Guid("7ab6f3d0-f3d0-4d15-8b4f-120f84fa9217"),
                    Name = "Hold / Resume",
                    LabelAr = "تعليق الطلب / استكمال الطلب",
                    LabelEn = "Hold / Resume",
                    ActionTakenLabelAr = "تعليق الطلب / استكمال الطلب",
                    ActionTakenLabelEn = "Hold / Resume",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN2",
                    IsLocalAction = false,
                    ActionCode = "HOLD_RESUME"
                },
                new Action{
                    Id = new Guid("283a68ea-5bbc-4c25-89d6-f6ccec96a463"),
                    Name = "Hold",
                    LabelAr = "تعليق الطلب",
                    LabelEn = "Hold",
                    ActionTakenLabelAr = "تعليق الطلب",
                    ActionTakenLabelEn = "Hold",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "BLUE2",
                    IsLocalAction = false,
                    ActionCode = "HOLD"
                },
                new Action{
                    Id = new Guid("680d06b1-adff-4b2e-ad8f-3eea458ef294"),
                    Name = "Resume",
                    LabelAr = "استكمال الطلب",
                    LabelEn = "Resume",
                    ActionTakenLabelAr = "استكمال الطلب",
                    ActionTakenLabelEn = "Resume",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "BLUE2",
                    IsLocalAction = false,
                    ActionCode = "RESUME"
                },
                new Action
                {
                    Id = new Guid("29e929fe-5107-4db7-89a4-5361f2d4b53a"),
                    Name = "Approve",
                    LabelEn = "Approve",
                    LabelAr = "موافقة",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Approved",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "APPROVE_DEEMED",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("6f289107-6fc6-44bc-b8a4-a040658d0d23"),
                    Name = "Reject",
                    LabelAr = "رفض",
                    LabelEn = "Reject",
                    ActionTakenLabelAr = "مرفوض",
                    ActionTakenLabelEn = "Rejected",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REJECT_DEEMED",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("37e828b5-0b29-4e8e-b184-602d2e667334"),
                    Name = "Send Back",
                    LabelAr = "إعادة الطلب",
                    LabelEn = "Send Back",
                    ActionTakenLabelAr = "تم إعادته",
                    ActionTakenLabelEn = "Sent Back",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDBACK_DEEMED",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },
                new Action
                {
                    Id = new Guid("1b1d2380-2b1e-4899-8774-f83663f9def4"),
                    Name = "Delegation",
                    LabelAr = "تفويض",
                    LabelEn = "Delegation",
                    ActionTakenLabelAr = "تفويض",
                    ActionTakenLabelEn = "Delegation",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "DELEGATION",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },

                new Action
                {
                    Id = new Guid("eaa93733-7208-4ec8-871a-c9e8cde7f997"),
                    Name ="Complete",
                    LabelAr = "استكمال الطلب",
                    LabelEn = "Complete",
                    ActionTakenLabelAr = "استكمال الطلب",
                    ActionTakenLabelEn = "Complete",
                    ActionCode = "COMPLETE_ATTACHMENT",
                    IsAttachmentRequired = true,
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },

                    new Action
                {
                    Id = new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                    Name = "Reject",
                    LabelAr = "رفض التظلم",
                    LabelEn = "Reject Grievance",
                    ActionTakenLabelAr = "رفض التظلم",
                    ActionTakenLabelEn = "Reject Grievance",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "MANAGER_GRIEVANCE_REJECT",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                       new Action
                {
                    Id = new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"),
                    Name = "Reject",
                    LabelAr = "رفض التسوية والتصعيد",
                    LabelEn = "Reject Settlement and escalate",
                    ActionTakenLabelAr = "رفض التسوية والتصعيد",
                    ActionTakenLabelEn = "Reject Settlement and escalate",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REQUESTER_GRIEVANCE_REJECT",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                       new Action
                {
                    Id = new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"),
                    Name ="Approve",
                    LabelAr = "تأييد تظلم الموظف",
                    LabelEn = "Support Requester Grievance",
                    ActionTakenLabelAr = "تأييد تظلم الموظف",
                    ActionTakenLabelEn = "Support Requester Grievance",
                    ActionCode = "MANAGER_GRIEVANCE_APPROVE",
                    IsAttachmentRequired = false,
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                         new Action
                {
                    Id = new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                    Name ="Approve",
                    LabelAr = "القبول بالتسوية واغلاق الطلب",
                    LabelEn = "Accept Settlement and close",
                    ActionTakenLabelAr = "القبول بالتسوية واغلاق الطلب",
                    ActionTakenLabelEn = "Accept Settlement and close",
                    ActionCode = "REQUESTER_GRIEVANCE_APPROVE",
                    IsAttachmentRequired = false,
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("266eca17-a41c-4162-b2c5-378c84819b78"),
                    Name ="Return Car",
                    LabelAr = "ارجاع السيارة",
                    LabelEn ="Return Car",
                    ActionTakenLabelAr = "ارجاع السيارة",
                    ActionTakenLabelEn ="Return Car",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "APPROVED_RETURN_CAR",
                    StyleCode = "GREEN",
                    IsLocalAction = false
                },
                new Action
                 {
                    Id = new Guid("9e68349d-7e17-4477-85aa-6c9eabd3add4"),
                    Name = "Select",
                    LabelEn = "Select",
                    LabelAr = "اختيار",
                    ActionTakenLabelAr = "تم الاختيار",
                    ActionTakenLabelEn = "Selected",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "SELECT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                 {
                    Id = new Guid("be066e79-81a6-4154-ac65-863107a41e06"),
                    Name = "Set Interview",
                    LabelEn = "Set Interview",
                    LabelAr = "تحديد مقابلة",
                    ActionTakenLabelAr = "تم تحديد مقابلة",
                    ActionTakenLabelEn = "Interview setted",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "SET_INTERVIEW",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                 new Action
                 {
                    Id = new Guid("5f45b52c-8b93-4bb9-a0e6-b0e09bf56090"),
                    Name = "Consult",
                    LabelEn = "Consult",
                    LabelAr = "استشارة",
                    ActionTakenLabelAr = "تمت الاستشارة",
                    ActionTakenLabelEn = "Consulted",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "CONSULT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                 new Action
                {
                    Id = new Guid("c6a7c11b-7423-42af-9ea9-bd448c0404a5"),
                    Name = "Need More Information",
                    LabelAr = "طلب المزيد من المعلومات",
                    LabelEn = "Need More Info",
                    ActionTakenLabelAr = "المزيد من المعلومات",
                    ActionTakenLabelEn = "More Info",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "NEED_MORE_INFO",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },
                 new Action{
                    Id= new Guid("c88b1952-65ba-4aeb-9f91-9ea2aaec17bd"),
                    Name = "Fill Data",
                    LabelAr = "إملأ البيانات",
                    LabelEn = "Fill Data",
                    ActionTakenLabelAr = "تم ملء البيانات",
                    ActionTakenLabelEn = "Data Filled",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    StyleCode = "BLUE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false,
                    ActionCode = "FILL_DATA"
                },
                 new Action
                {
                    Id = new Guid("30f43a34270247aabc990664859770db"),
                    Name = "Handover Request",
                    LabelAr = "طلب التسليم",
                    LabelEn = "Handover Request",
                    ActionTakenLabelAr = "تم التسليم",
                    ActionTakenLabelEn = "Handovered",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "HANDOVER",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false,
                },
                 new Action
                {
                    Id = new Guid("cf5cfb3d-7d00-4853-86bd-0741c38f4b45"),
                    Name = "HCDG Support",
                    LabelAr = "دعم وكيل رأس المال البشرى",
                    LabelEn = "HCDG Support",
                    ActionTakenLabelAr = "دعم وكيل رأس المال البشرى",
                    ActionTakenLabelEn = "HCDG Support",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "HCDGSUPPORT",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false,
                },
                new Action
                {
                    Id = new Guid("7d23cd50-8e19-4787-92ed-f6d9858ec558"),
                    Name = "Sendback To Requester",
                    LabelAr = "إعادة إلى مقدم الطلب",
                    LabelEn = "Sendback To Requester",
                    ActionTakenLabelAr = "إعادة إلى مقدم الطلب",
                    ActionTakenLabelEn = "Sendback To Requester",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDBACKTOREQUESTER",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },
                new Action
                {
                    Id = new Guid("cc642691-d51e-4855-95a3-3afc38d95b55"),
                    Name = "Accepts",
                    LabelAr = "قبول",
                    LabelEn = "Accepts",
                    ActionTakenLabelAr = "تمت  القبول",
                    ActionTakenLabelEn = "Accepts",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "ACCEPTS",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("4f7986f2-61fa-4bee-b376-53d037149752"),
                    Name = "Pass",
                    LabelAr = "موافقة",
                    LabelEn = "Pass",
                    ActionTakenLabelAr = "تمت الموافقة",
                    ActionTakenLabelEn = "Passed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "PASS",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("b253a81e-218d-4a2f-9b69-8e068fd90e45"),
                    Name = "Fixed",
                    LabelAr = "قبول",
                    LabelEn = "Fixed",
                    ActionTakenLabelAr = "تمت  القبول",
                    ActionTakenLabelEn = "Fixed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = true,
                    ActionCode = "FIXED",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("0b068c52-95f1-41b1-abd6-d6eb90f7abbd"),
                    Name = "Fail",
                    LabelAr = "فشل",
                    LabelEn = "Fail",
                    ActionTakenLabelAr = "تم الفشل",
                    ActionTakenLabelEn = "Failed",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "FAIL",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("29209be5-164c-4af3-9624-628176b62680"),
                    Name = "Clear",
                    LabelAr = "لائق",
                    LabelEn = "Clear",
                    ActionTakenLabelAr = "تمت معالجتها",
                    ActionTakenLabelEn = "Processed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "CLEAR",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"),
                    Name = "Not Clear",
                    LabelAr = "غير لائق",
                    LabelEn = "Not Clear",
                    ActionTakenLabelAr = "تمت معالجتها",
                    ActionTakenLabelEn = "Processed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "NOT_CLEAR",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("0290ed81-171f-44c6-a053-d2f4a2e56d38"),
                    Name = "Submit",
                    LabelAr = "تأكيد",
                    LabelEn = "Submit",
                    ActionTakenLabelAr = "تأكيد",
                    ActionTakenLabelEn = "Submit",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SUBMIT",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                 new Action
                {
                    Id = new Guid("1f18be88-e4aa-43ae-af4e-bd2050d077ca"),
                    Name = "Send Back To Recruiter",
                    LabelAr = "إعادة الطلب إلي اخصائي التوظيف",
                    LabelEn = "Send Back To Recruiter",
                    ActionTakenLabelAr = "تم إعادته إلي اخصائي التوظيف",
                    ActionTakenLabelEn = "Sent Back To Recruiter",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDBACK_TO_RECRUITER",
                    StyleCode = "ORANGE",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                 new Action
                {
                    Id = new Guid("e52b07a1-7637-4b70-9184-afdd1d5b4b34"),
                    Name = "Re-Publish",
                    LabelAr = "إعادة النشر",
                    LabelEn = "Re-Publish",
                    ActionTakenLabelAr = "تم إعادة نشر الطلب",
                    ActionTakenLabelEn = "Re-Published",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "REPUBLISH",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("9a7ed802-39bb-4753-a060-f3d0b4d66124"),
                    Name = "Exemption",
                    LabelEn = "Exemption",
                    LabelAr = "استثناء",
                    ActionTakenLabelAr = "استثناء",
                    ActionTakenLabelEn = "Exemption",
                    IsCommentRequired = true,
                    IsAttachmentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "EXEMPTION",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("b4f655a6-9499-4329-9ec4-a7e19fe31bd6"),
                    Name = "Decline",
                    LabelAr = "رفض",
                    LabelEn = "Decline",
                    ActionTakenLabelAr = "مرفوض",
                    ActionTakenLabelEn = "Decline",
                    IsCommentRequired = true,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "DECLINE",
                    StyleCode = "RED",
                    ButtonStyleCode = "SECONDARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("bfe8a48b-d652-4738-a902-0b539f8312ad"),
                    Name = "Send To Team User",
                    LabelAr = "إعادة الطلب الى الفريق",
                    LabelEn = "Send To Team User",
                    ActionTakenLabelAr = "تم إعادته الى الفريق",
                    ActionTakenLabelEn = "Send To Team User",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "SENDTOTEAMUSER",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = true
                },
                new Action
                {
                    Id = new Guid("68aa5c16-ce4b-456b-a222-effb789a0b07"),
                    Name = "Complete",
                    LabelAr = "تم إكتمال الطلب",
                    LabelEn = "Complete",
                    ActionTakenLabelAr = "تم إكتمال الطلب",
                    ActionTakenLabelEn = "Completed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "COMPLETE_TASK",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
                new Action
                {
                    Id = new Guid("8d82d209-2788-40ca-8af3-9293555ca0de"),
                    Name = "Complete",
                    LabelAr = "تم إكتمال الطلب",
                    LabelEn = "Complete",
                    ActionTakenLabelAr = "تم إكتمال الطلب",
                    ActionTakenLabelEn = "Completed",
                    IsCommentRequired = false,
                    IsFormValidateBeforeExecuteActionRequired = false,
                    ActionCode = "COMPLETEJIRA",
                    StyleCode = "GREEN",
                    ButtonStyleCode = "PRIMARY",
                    IsLocalAction = false
                },
            };
        }

        public List<RequestActivityType> SeedRequestActivityTypes()
        {
            return new List<RequestActivityType>
            {
                new RequestActivityType
                {
                    Id = new Guid("C357F2C9-A773-4B98-87AD-221804633C42"),
                    NameAr = "تقديم الطلب",
                    NameEn = "Request Submission"
                },
                new RequestActivityType
                {
                    Id = new Guid("90865B29-E850-4927-A592-2EEE4A0D48B6"),
                    NameAr = "تعليق",
                    NameEn = "Comment"
                },
                new RequestActivityType
                {
                    Id = new Guid("89A775D8-EB14-438D-A237-B125E84C427C"),
                    NameAr = "تغيير حالة",
                    NameEn = "ChangeStatus"
                },
                new RequestActivityType
                {
                    Id = new Guid("6BD2E5A5-B749-4022-B20A-DEF164EE79C4"),
                    NameAr = "اتخذ أجراء",
                    NameEn = "TakeAction"
                },
                new RequestActivityType
                {
                    Id = new Guid("909beb2b-3cb6-459a-b399-cab5185becf3"),
                    NameAr = "رفع ملحقات",
                    NameEn = "Uploading Attachments"
                }
            };
        }

        public List<Category> SeedCategories()
        {
            return new List<Category>
            {
                new Category
                {
                    Id = new Guid("2a5e474f-b319-4f00-8908-6ea092668778"),
                    NameEn = "Human Resource",
                    NameAr = "الموارد البشرية",
                    Parent = null,
                    Order = 2
                },
                new Category
                {
                    Id = new Guid("99BE2F6F-8D08-491F-8DCA-523DB1E2DF4F"),
                    NameEn = "HR Services",
                    NameAr = "خدمات رأس المال البشري",
                    ParentId = new Guid("2a5e474f-b319-4f00-8908-6ea092668778")
                },
                new Category
                {
                    Id = new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                    NameEn = "IT Help Desk",
                    NameAr = "خدمات الدعم الفني",
                    ParentId = null,
                    Order = 3
                },
                new Category
                {
                    Id = new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"),
                    NameEn = "IT Report Issue",
                    NameAr = "الإبلاغ عن مشكلة",
                    ParentId = new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1")
                },
                new Category
                {
                    Id = new Guid("9b1a9a96-1257-4565-af4c-394b4382fd9e"),
                    NameEn = " IT New Request",
                    NameAr = "طلب خدمة جديدة",
                    ParentId = new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1")
                },
                new Category
                {
                    Id = new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"),
                    NameEn = "Administration",
                    NameAr = "الإدارة",
                    ParentId = null,
                    Order = 1
                },
                new Category
                {
                    Id = new Guid("9d791467-799c-4134-804a-139484645ec0"),
                    NameEn = "Admin",
                    NameAr = "الخدمات العامة",
                    ParentId = new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b")
                }
            };
        }

        public List<ServiceCategory> SeedServiceCategories()
        {
            return new List<ServiceCategory>
            {
                new ServiceCategory
                {
                    Id = new Guid("45937b28-cebe-49d6-b444-9abc09a9b5e6"),
                    NameEn = "Operations",
                    NameAr = "العمليات",
                    CategoryId = new Guid("0E8540CD-DBA1-4AD9-A0B7-08D9FAC39CEE"),
                },
                new ServiceCategory
                {
                    Id = new Guid("5ab26dd2-6730-4c41-aa5f-77b1d09d273d"),
                    NameEn = "Finance & Administration",
                    NameAr = "الشؤون المالية والإدارية",
                    CategoryId = new Guid("45E4F522-B48B-4A9D-9B22-08DA40C3D048"),
                },
                new ServiceCategory
                {
                    Id = new Guid("6c133ce7-b388-4ea3-b955-dbd7f13167a5"),
                    NameEn = "Human Capital",
                    NameAr = "رأس المال البشري",
                    CategoryId = new Guid("2A5E474F-B319-4F00-8908-6EA092668778"),
                },
                new ServiceCategory
                {
                    Id = new Guid("d0ae728e-3cb6-45a7-b311-c19f75ec93b5"),
                    NameEn = "IT & Digitization",
                    NameAr = "الأنظمة التقنية والرقمنة",
                    CategoryId = new Guid("F9EB1316-BEB1-4C15-BF97-9013EF3F73D1"),
                },
                new ServiceCategory
                {
                    Id = new Guid("51645e0b-0283-4dca-b246-39e8f7bce6c3"),
                    NameEn = "Corporate Communications & awareness",
                    NameAr = "التواصل المؤسسي والتوعية",
                    CategoryId = new Guid("3A6DF886-226B-46BE-9510-021874C1ACBC"),
                },
                new ServiceCategory
                {
                    Id = new Guid("0efccfa6-767f-4839-80fe-f4c9325ccb5f"),
                    NameEn = "Governance & Compliance",
                    NameAr = "الحوكمة والامتثال",
                    CategoryId = new Guid("E2AB428E-82D1-411C-8C06-369C095774B7"),
                },
                new ServiceCategory
                {
                    Id = new Guid("0afe8fea-4864-40f4-a566-f99adc4bb1bf"),
                    NameEn = "Operations",
                    NameAr = "العمليات",
                    CategoryId = new Guid("F5D1D563-CB57-47DA-AC87-9570992458B7"),
                },
                new ServiceCategory
                {
                    Id = new Guid("b77544b1-842f-42fb-8119-2cfea59e4c5e"),
                    NameEn = "Strategy & Development",
                    NameAr = "الاستراتيجية والتطوير",
                    CategoryId = new Guid("B1E684BB-09D3-490A-A303-421D5560F789"),
                },
                new ServiceCategory
                {
                    Id = new Guid("a44acdda-2d33-47db-a3d0-a1b7667e8e38"),
                    NameEn = "Facilities Management",
                    NameAr = "إدارة  المرافق",
                    CategoryId = new Guid("119EB1B4-108C-4AB1-869E-9F43A08F06AF"),
                },
            };
        }
        public List<RequestPendingOn> SeedRequestPendingOns()
        {
            return new List<RequestPendingOn>
            {new RequestPendingOn

                {
                    Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                    NameAr = "اخصائي التوظيف",
                    NameEn = "Recruiter",
                    PendingOnCode = "Recruiter"
                },
                new RequestPendingOn

                {
                    Id = new Guid("dd728325-6045-4d8c-a5d9-f4ded45028f2"),
                    NameAr = "النظام",
                    NameEn = "EMS Sytem",
                    PendingOnCode = "EMSSystem"
                },
                new RequestPendingOn
                {
                    Id = new Guid("dd728325-6045-4d8c-a4d9-f4ded45028f2"),
                    NameAr = "العمليات المركزية",
                    NameEn = "Central operations",
                    PendingOnCode = "CentralOperation"
                },
                new RequestPendingOn
                {
                    Id = new Guid("6EEA2D4B-8BBD-6545-BDEC-0410111E23DB"),
                    NameAr = "المدير المباشر",
                    NameEn = "Direct Manager",
                    PendingOnCode = "DM"
                },
                new RequestPendingOn
                {
                    Id = new Guid("6EEA7D4B-8BBD-7245-BDEC-0410111E64DB"),
                    NameAr = "عمليات رأس المال البشري",
                    NameEn = "HR Team",
                    PendingOnCode = "HR_TEAM"
                }, new RequestPendingOn
                {
                    Id = new Guid("39c19fcd-3585-4faf-8665-993b351651d4"),
                    NameAr = "عمليات رأس المال البشري",
                    NameEn = "HR Team",
                    PendingOnCode = "EmpServicesSectionHead"
                },
                new RequestPendingOn
                {
                    Id = new Guid("E2A8439B-B532-4486-8FAA-806AF74B0F51"),
                    NameAr = "فريق الماليات",
                    NameEn = "Payroll Team",
                    PendingOnCode = "PAYROLL_TEAM"
                },
                new RequestPendingOn
                {
                    Id = new Guid("CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D"),
                    NameAr = "لا يوجد",
                    NameEn = "N/A",
                    PendingOnCode = "NONE"
                },
                new RequestPendingOn
                {
                    Id = new Guid("cea19ff4-b741-4bbd-84a4-8dc4219bf765"),
                    NameAr = "إعداد البطاقة",
                    NameEn = "Card Preparation",
                    PendingOnCode = "CARD_PRINT"
                },
                new RequestPendingOn
                {
                    Id = new Guid("e728143c-d13c-4993-b05b-6929237c11fe"),
                    NameAr = "موظف الخدمات",
                    NameEn = "IT Help Desk",
                    PendingOnCode = "ITHelpDesk"
                },
                new RequestPendingOn
                {
                    Id = new Guid("d44a8896-419d-4d23-8259-12a61d2f95d0"),
                    NameAr = "مدير",
                    NameEn = "Manager",
                    PendingOnCode = "MANAGER"
                },
                new RequestPendingOn
                {
                    Id = new Guid("bd353ab2-6773-4c94-baa3-72e07ce17ee8"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_GOSI"
                },
                new RequestPendingOn()
                {
                    Id = new Guid("79987f96-4001-4861-8117-21d885ac4568"),
                        NameAr = "عمليات رأس المال البشري",
                        NameEn = "HR Team",
                        PendingOnCode = "HRServicesVisa"

                },
                new RequestPendingOn
                {
                    Id = new Guid("5ca9b685-1c79-4b3d-a4c8-a51df1f5f8af"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Followup"
                },
                new RequestPendingOn
                {
                    Id = new Guid("409a3ac5-8187-4f16-8bed-67f575bbf351"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Medical"
                },
                new RequestPendingOn
                {
                    Id = new Guid("d1bfd01b-ec37-4548-9fab-6b7bb91f80e2"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Salaries"
                },
                new RequestPendingOn
                {
                    Id = new Guid("23b1deec-a297-4a91-9b72-ebdcc217490e"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_BusinessTrips"
                },
                new RequestPendingOn
                {
                    Id = new Guid("3cdc61fd-a2fe-43b3-9865-3490ea2aede9"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Registration"
                },
                new RequestPendingOn
                {
                    Id = new Guid("47e921dc-e233-42b5-8795-bced09195243"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Civil"
                },
                new RequestPendingOn
                {
                    Id = new Guid("cac525be-9f82-471f-a115-f07faf801571"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_COVID"
                },
                new RequestPendingOn
                {
                    Id = new Guid("34cc6c81-84d4-4959-a201-1f6d986e3e4e"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HR_Vacation"
                },
                new RequestPendingOn
                {
                    Id = new Guid("a29ee3e8-4b46-4210-ace0-1899e552ad6a"),
                    NameEn = "HR Team",
                    NameAr = "فريق خدمات رأس المال البشري",
                    PendingOnCode = "HRChangeIBAN"
                },
                new RequestPendingOn
                {
                    Id = new Guid("0c94d4dc-5d4c-45b0-9eb9-f942cb7801eb"),
                    NameAr = "مقدم الطلب",
                    NameEn = "Requester",
                    PendingOnCode = "REQUESTER"
                },
                new RequestPendingOn
                {
                    Id = new Guid("d6c77166-02a5-4785-afb4-4ee0c63f2886"),
                    NameAr = "الموظف",
                    NameEn = "Employee",
                    PendingOnCode = "EMPLOYEE"
                },
                new RequestPendingOn
                {
                    Id = new Guid("d1d24e4d-0f59-4f51-bea8-7212697e92c3"),
                    NameAr = "محلل برامج راس المال البشري",
                    NameEn = "HC Framework Analyst",
                    PendingOnCode = "HCAnalyst"
                },
                new RequestPendingOn
                {
                    Id = new Guid("aff3670d-bc18-4378-80c3-bce16e8eb492"),
                    NameAr = "اخصائي برامج راس المال البشري",
                    NameEn = "HC Framework Specialist",
                    PendingOnCode = "HCSpecailist"
                },
                new RequestPendingOn
                {
                    Id = new Guid("ae059932-ad54-48a4-a83a-26aceaed8206"),
                    NameAr = "رئيس قسم برامج راس المال البشري",
                    NameEn = "HC Framework  Manager",
                    PendingOnCode = "HCManager"
                },
                new RequestPendingOn
                {
                    Id = new Guid("4590dc63-36cb-4d39-a425-1dadb688a131"),
                    NameAr = "مدير عام راس المال البشري",
                    NameEn = "HC GM",
                    PendingOnCode = "human_capital_general_manager"
                },
                new RequestPendingOn
                {
                    Id = new Guid("c2004863-c438-4be7-811b-a839ca1acd6c"),
                    NameAr = "مركز التميز",
                    NameEn = "Center Of Excellence",
                    PendingOnCode = "CenterOfExcellence"
                },
                new RequestPendingOn
                {
                    Id = new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"),
                    NameAr = "مسؤول استقطاب الكفاءات و المهارات",
                    NameEn = "Talent Acquisition Officer",
                    PendingOnCode = "TalentAcquisitionOfficer"
                },
                new RequestPendingOn
                {
                    Id = new Guid("8ba696b4-db9c-4354-a679-35f3f91e16dc"),
                    NameAr = "مدير القطاع",
                    NameEn = "Business Unit Manager",
                    PendingOnCode = "BusinessUnitManager"
                },
                new RequestPendingOn
                {
                    Id = new Guid("b049ded9-91db-4459-8fcf-1d03c7f5a977"),
                    NameAr = "القسم المالي",
                    NameEn = "Finance Department",
                    PendingOnCode = "FinanceDepartment"
                },
                new RequestPendingOn
                {
                    Id = new Guid("58cd87f4-719f-4a6c-9989-4b2eef89069c"),

                        NameAr = "مسؤل إجازات الحجر الصحي",
                        NameEn = "HR Quarantine Leave",
                        PendingOnCode = "HR_Quarantine_Leave"

                },
                new RequestPendingOn
                {
                    Id = new Guid("daa3561b947644c6960ef51d355a5a81"),
                    NameAr = "عمليات رأس المال البشري",
                    NameEn = "HR Team",
                    PendingOnCode = "HRServices"
                },
                new RequestPendingOn
                {
                    Id = new Guid("97d62075-5408-4466-be79-57397cd15306"),
                    NameAr = "عمليات رأس المال البشري",
                    NameEn = "HR Team",
                    PendingOnCode = "HRServicesBT"
                },
                new RequestPendingOn
                {
                    Id = new Guid("22684c84-dc60-408b-9048-a8a7a28c8df4"),
                    NameAr = "مسؤول التدريب",
                    NameEn = "LMS Officer",
                    PendingOnCode = "LMSOfficer"
                },
                new RequestPendingOn
                {
                    Id = new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                    NameEn = "LMS Section Head",
                    NameAr = "رئيس التدريب",
                    PendingOnCode = "lms_section_head"
                },
                new RequestPendingOn
                {
                    Id = new Guid("f1abc1c5-397b-485f-a05b-3a859ebf215f"),
                    NameEn = "LMS Group",
                    NameAr = "مسؤول التدريب",
                    PendingOnCode = "LMSGroup"
                },
                new RequestPendingOn
                {
                    Id = new Guid("485590e9-ce78-4e68-8584-cc334869c766"),
                    NameEn = "Business process associate analyst",
                    NameAr = "محلل مشارك عمليات الأعمال",
                    PendingOnCode = "BusinessProcessAssociateAnalyst"
                },
                new RequestPendingOn
                {
                    Id = new Guid("a529cc21-137f-4f73-aca8-135545f8845b"),
                    NameAr = "موظف التأمين الصحي",
                    NameEn = "Medical Insurance Employee",
                    PendingOnCode = "MedicalInsuranceEmployee"
                },
                new RequestPendingOn
                {
                    Id = new Guid("baa7f9ca-ac48-4e92-b4f2-94b28aacb346"),
                    NameAr = "مدير مركز رعاية الموظفين",
                    NameEn = "Employee Care Center Manager",
                    PendingOnCode = "EmployeeCareCenterManager"
                },
                new RequestPendingOn
                {
                    Id = new Guid("8a9ec128-617a-4556-aa51-ebc6a04c2aaa"),
                    NameAr = "مدير خدمات رأس المال البشري",
                    NameEn = "Human Capital Services Director",
                    PendingOnCode = "HumanCapitalServicesDirector"
                }
                ,
                new RequestPendingOn
                {
                    Id = new Guid("59622674-8e46-4292-a35d-0795bc59c2e2"),
                    NameAr = "رئيس قسم العمليات المركزية",
                    NameEn = "Central Operations Section Head",
                    PendingOnCode = "CentralOperationsSectionHead"
                },

                new RequestPendingOn
                {
                    Id = new Guid("544081dd-0d91-4139-8b28-4eacd71dda63"),
                    NameAr = "مدير مساعد العمليات المركزية",
                    NameEn = "Assist Director Central Operations",
                    PendingOnCode = "AssistDirectorCentralOperations"
                },

                new RequestPendingOn
                {
                    Id = new Guid("2d8c50ab-f7a7-4391-b99b-43678e9647bd"),
                    NameAr = "مدير العمليات المركزية",
                    NameEn = "Director Central Operations",
                    PendingOnCode = "DirectorCentralOperations"
                },
                new RequestPendingOn
                {
                    Id = new Guid("0afd2798-d8cd-4565-aa86-a491136f06dc"),
                    NameAr = "مدير البنية التحتية وادارة الأنظمة",
                    NameEn = "Infrastructure and Systems Management Manager",
                    PendingOnCode = "InfrastructureAndSystemMgmtManager"
                },


                new RequestPendingOn
                {
                    Id = new Guid("6388f213-79e4-455a-8d87-b8a6e1a2b7e9"),
                    NameAr = "مهندس بنية تحتية رئيسي مختص",
                    NameEn = "Seasoned Infrastructure Lead Engineer",
                    PendingOnCode = "SeasonedInfrastructureLeadEngineer"
                },
                new RequestPendingOn
                {
                    Id = new Guid("d6161118-2b11-4000-86f4-4f3db6afedd6"),
                    NameAr = "مدير جيرا",
                    NameEn = "JIRA Administrator Employee",
                    PendingOnCode = "JiraAdmin"
                },

                new RequestPendingOn
                {
                    Id = new Guid("a6dfabea-eaa1-4362-9674-1780ef329ab4"),
                    NameAr = "موظف تنفيذ جيرا",
                    NameEn = "Execution Employee",
                    PendingOnCode = "JiraExecutionEmp"
                },
                new RequestPendingOn

                    {
                        Id = new Guid("6d85276d-c83e-4fbe-b8e1-22fa4c7cd6c6"),
                        NameAr = "وكالة الشؤون الأمنية",
                        NameEn = "Security Affairs Agency",
                        PendingOnCode = "SecurityAffairsAgency"
                    },
                new RequestPendingOn
                {
                    Id = new Guid("d4b8b2a7-c23a-46f8-b7e2-0e0719411d5c"),
                    NameAr = "رئيس قسم المزادات",
                    NameEn = "Auctions Section Head",
                    PendingOnCode = "AuctionsSectionHead"
                },



                new RequestPendingOn
                {
                    Id = new Guid("039b72ce-8ee2-4078-ac5c-73230460c58b"),
                    NameAr = "مدير مساعد الديون",
                    NameEn = "Debit Assistant Director",
                    PendingOnCode = "DebitAssistantDirector"
                },


                new RequestPendingOn
                {
                    Id = new Guid("267cf90b-d2fc-4e9a-88e4-d3005ef9f626"),
                    NameAr = "مدير المنفذ",
                    NameEn = "Port Manager",
                    PendingOnCode = "PortManager"
                },


                new RequestPendingOn
                {
                    Id = new Guid("6bd7b1d1-78cc-4c08-a4fc-1e0706625018"),
                    NameAr = "وكالة الشؤون الأمنية",
                    NameEn = "Security Affairs Agency",
                    PendingOnCode = "SecurityAffairsAgency"
                },


                new RequestPendingOn
                {
                    Id = new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"),
                    NameAr = "مدير ادارة تصميم وتخطيط القوى العاملة",
                    NameEn = "Director of Workforce, Design and Planning",
                    PendingOnCode = "DirectorOfWorkforceDesignAndPlanning"

                },


                new RequestPendingOn
                {
                    Id = new Guid("17e7da4d-7513-45cd-9e24-20e4ee7d70d6"),
                    NameAr = "مدير ادارة خدمات الموظفين",
                    NameEn = "Administration Manager of Employees Services",
                    PendingOnCode = "AdministrationManagerOfEmployeesServices"
                },


                new RequestPendingOn
                {
                    Id = new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"),
                    NameAr = "وكيل راس المال البشري",
                    NameEn = "Deputy of Human Capital",
                    PendingOnCode = "DeputyOfHumanCapital"
                },
                new RequestPendingOn
                {
                Id = new Guid("d8129dc1-8704-4316-85ba-c0df73853d2c"),
                NameAr = "لجنة الظروف الخاصة",
                NameEn = "Special Circumstances Committee",
                PendingOnCode = "SpecialCircumCommittee"
            },
                new RequestPendingOn
                {
                    Id = new Guid("ba789f3a-5080-4563-a578-ad6567083932"),
                    NameAr = "الدعم الفني بالجمارك",
                    NameEn = "Custom Operations",
                    PendingOnCode = "CustomOperations"
                },
                new RequestPendingOn
                {
                    Id = new Guid("1860119e-9e2e-4fec-b941-c7118b4a4021"),
                    NameAr = "الدعم الفني لأمن المعلومات",
                    NameEn = "Security Operations",
                    PendingOnCode = "SecurityOperations"
                },
                new RequestPendingOn
                {
                    Id = new Guid("8e59352e-6ddd-46cd-95fd-729542016eec"),
                    NameAr = "الدعم الفني",
                    NameEn = "IT Helpdesk",
                    PendingOnCode = "RemedyTeam"
                },
                new RequestPendingOn
                {
                    Id = new Guid("27A30B3C-7FE7-4D70-975F-E37943320372"),
                    NameAr = "عضو اللجنة",
                    NameEn = "Committee",
                    PendingOnCode = "Committee"
                },
                new RequestPendingOn
                {
                    Id = new Guid("E0A72BB8-BF7D-4E2E-8DBA-D892B65C8936"),
                    NameAr = "رئيس اللجنة",
                    NameEn = "Chairman of the Committee",
                    PendingOnCode = "ChairmanOfCommittee"
                },
                new RequestPendingOn
                {
                    Id = new Guid("790AFF74-77A7-4C2F-A271-6BE2CA27FB84"),
                    NameAr = "موظف دعم العمليات الجمركية",
                    NameEn = "Customs Operation Support Employee",
                    PendingOnCode = "CustomsOpSupportEmployee"
                },
                new RequestPendingOn
                {
                    Id = new Guid("6AC796B1-25CD-44DD-BF37-111107545820"),
                    NameAr = "مشرف دعم العمليات الجمركية",
                    NameEn = "Customs Operation Support Supervisor",
                    PendingOnCode = "CustomsOpSupportSupervisor"
                },
                new RequestPendingOn
                {
                    Id = new Guid("2C6F24EC-B1A2-4CC9-90E5-9720F478E34A"),
                    NameAr = "المدير المباشر الحالي",
                    NameEn = "Current Direct Manager",
                    PendingOnCode = "CurrentDM"
                },

                new RequestPendingOn
                {
                    Id = new Guid("57B2B9C2-DCD6-4BBA-842F-49A8C658C271"),
                    NameAr = "المدير العام الحالي",
                    NameEn = "Current General Manager",
                    PendingOnCode = "CurrentGM"
                },

                new RequestPendingOn
                {
                    Id = new Guid("95772509-C7AC-47FE-9770-A677C33DBEFF"),
                    NameAr = "المدير المباشر المستقبلي",
                    NameEn = "Future Direct Manager",
                    PendingOnCode = "FutureDM"
                },

                new RequestPendingOn
                {
                    Id = new Guid("AB9600F2-7A64-4B55-9D32-5EADCBC6C72A"),
                    NameAr = "الوكيل الحالي للموظف",
                    NameEn = "Current Deputy of Employee",
                    PendingOnCode = "CurrentDeputyOfEmployee"
                },

                new RequestPendingOn
                {
                    Id = new Guid("8826B38B-6266-401B-99BB-BEA161CBBE39"),
                    NameAr = "الوكيل المستقبلي للموظف",
                    NameEn = "Future Deputy of Employee",
                    PendingOnCode = "FutureDeputyOfEmployee"
                },
                new RequestPendingOn
             {
             Id = new Guid("36b17ee6-b98c-4589-b017-71f5df88634f"),
             NameAr = "صاحب العمل",
             NameEn = "Business Owner",
             PendingOnCode = "BusinessOwner"
             },



             new RequestPendingOn
             {
             Id = new Guid("4e743868-1c91-416f-a2d1-a40ec21f2337"),
             NameAr = "مدير مالك التطبيق",
             NameEn = "Application Owner Manager",
             PendingOnCode = "ApplicationOwnerManager"
             },



             new RequestPendingOn
             {
             Id = new Guid("021aa5fa-5da4-4068-9750-bbea1adad156"),
             NameAr = "فريق إدارة الوصول إلى الهوية",
             NameEn = "Identity Access Management Team",
             PendingOnCode = "IdentityAccMngmtTeam"
             },

             new RequestPendingOn
            {
            Id = new Guid("00d66e8f-7deb-4dfc-a182-e00dc6a7ba94"),
            NameAr = "الموافق",
            NameEn = "Approver",
            PendingOnCode = "Approver"
            },

            new RequestPendingOn
            {
            Id = new Guid("0a603e5a-3c04-4905-9eeb-a2005ab2183a"),
            NameAr = "متطلب الشراء",
            NameEn = "Assigned PR Initiator",
            PendingOnCode = "PRInitiator"
            },

            new RequestPendingOn
            {
            Id = new Guid("b2869ee7-8288-4a69-8f7c-4d2c8c485e5e"),
            NameAr = "متطلب الشراء ٢",
            NameEn = "Assigned PR Initiator 2",
            PendingOnCode = "PRInitiator2"
            },

            new RequestPendingOn
            {
            Id = new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"),
            NameAr = "المشتريات",
            NameEn = "Procurement",
            PendingOnCode = "Procurement"
            },

            // Auction PendingOns 
            
            new RequestPendingOn
            {
            Id = new Guid("11889bf0-f100-427d-a5a6-07029c8483bb"),
            NameAr = "خدمات الإتصالات المؤسسية",
            NameEn = "Corporate Communications Services",
            PendingOnCode = "CorporateCommunicationServices"
            },



            // Inquiries PendingOns 
            new RequestPendingOn
            {
            Id = new Guid("4e6b1b3b-9904-4642-95e4-c93dab167ab5"),
            NameAr = " استفسار الشهادات و الخطابات",
            NameEn = "Certificates and Letters",
            PendingOnCode = "CertificatesInquiry"
            },

            new RequestPendingOn
            {
                Id = new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"),
                NameEn = "End of Service",
                NameAr = "استفسار نهاية الخدمة",
                PendingOnCode = "EndServiceInquiry"
            },
            new RequestPendingOn
            {
                Id = new Guid("3a3d8265-9b9c-4bf9-bdf2-1939c1867c54"),
                NameEn = "Expatriate Services",
                NameAr = "استفسار الإجراءات الحكومية",
                PendingOnCode = "ExpatriateInquiry"
            },
            new RequestPendingOn
            {
                Id = new Guid("e79cf852-5d76-4e8e-a81e-af5245fb903f"),
                NameEn = "Sakani Support",
                NameAr = "استفسار دعم التمويل السكني",
                PendingOnCode = "SakaniSupportInquiry"
            },new RequestPendingOn
            {
                Id = new Guid("1b1c2420-a432-499c-94bc-85555cf2cc36"),
                NameEn = "HR Call Center",
                NameAr = "استفسار برنامج الادخار",
                PendingOnCode = "SavingsProgInquiry"
            },
            new RequestPendingOn
            {
                Id = new Guid("7ce0fac9-c22a-488a-82e1-c29db5ab68e3"),
                NameEn = "Transfer Employees",
                NameAr = "استفسار تحول رأس المال البشري",
                PendingOnCode = "TransfreEmpInquiry"
            },
            new RequestPendingOn
            {
                Id = new Guid("8f728474-f68d-4042-b5f9-c0dbbd247d19"),
                NameEn = "Performance Appraisal Inquiry",
                NameAr = "استفسار نظام إدارة الأداء",
                PendingOnCode = "PerAppraisalInquiry"
            },
            new RequestPendingOn
            {
                Id = new Guid("c374e42a-1969-47f3-8e61-ddc85c19da13"),
                NameAr = "موظف العمليات المركزية",
                NameEn = "Central Operation Emp",
                PendingOnCode = "SeasonedOperationsAssociateOfficer"
            },
            new RequestPendingOn
            {
                Id = new Guid("3bc55004-ea44-4be5-8053-e142a53f1586"),
                NameAr = "نائب المحافظ للعمليات",
                NameEn = "Vice Governor of Operations",
                PendingOnCode = "ViceGovernorOfOperations"
            },
            new RequestPendingOn
            {
                Id = new Guid("b2a2b5c0-bcdc-4462-a408-94f4f1ce860a"),
                NameAr = "نائب المحافظ لتقنية المعلومات والرقمنة",
                NameEn = "Vice Governor for IT & Digitization",
                PendingOnCode = "ViceGovernorITDigitization"
            },
            new RequestPendingOn
            {
                Id = new Guid("17452894-ff76-4826-9efd-d3856f33ac43"),
                NameAr = "وكيل المحافظ للتواصل المؤسسي والتوعية",
                NameEn = "Deputy Governor of Communications & Awareness",
                PendingOnCode = "DeputyGovernorCommAwareness"
            },
            new RequestPendingOn
            {
                Id = new Guid("b6da68fd-3ea9-48c9-a6b0-69c78261801b"),
                NameAr = "مدير ذكاء الأعمال",
                NameEn = "BI Manager",
                PendingOnCode = "BIManager"
            },
            new RequestPendingOn
            {
                Id = new Guid("0caee1c1-885f-4c56-8872-10fe8ff30c27"),
                NameAr = "مدير إدارة الإصدار",
                NameEn = "Release Management Director",
                PendingOnCode = "ReleaseManagementDirector"
            },
            new RequestPendingOn
            {
                Id = new Guid("5adbebb4-d0fe-4818-b1d9-84af5e3bf861"),
                NameAr = "مدير الأنظمة وقواعد البيانات",
                NameEn = "Systems & Database Director",
                PendingOnCode = "SystemsDatabaseDirector"
            },
            new RequestPendingOn
            {
                Id = new Guid("69bba6b3-3970-4c10-91db-bf9cd747221e"),
                NameAr = "موظف إدارة الإصدار",
                NameEn = "Release Management Officer",
                PendingOnCode = "ReleaseManageOfficer"
            },
            new RequestPendingOn
            {
                Id = new Guid("689b7593-c18c-4e31-9dca-4eef05437191"),
                NameAr = "موظف الأنظمة وقواعد البيانات",
                NameEn = "Systems & Database Officer",
                PendingOnCode = "SystemDatabaseOfficer"
            },
            new RequestPendingOn
            {
                Id = new Guid("f2467d08-4bb0-4249-885a-c68faee053c2"),
                NameAr = "المراجعة الداخلية",
                NameEn = "Internal Audit",
                PendingOnCode = "InternalAudit"
            },
            new RequestPendingOn
            {
            Id = new Guid("43b4f451-12bd-48e8-a34a-27811543266b"),
            NameAr = "شركاء الأعمال",
            NameEn = "HRBP Team",
            PendingOnCode = "HRBPTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("971c8fd7-d40f-4ae3-bab5-539ddd952ded"),
            NameAr = "نائب محافظ الكيان المنقول",
            NameEn = "Deputy Governor of Transferred Entity",
            PendingOnCode = "DeputyGovernorOfTransEntity"
            },
            new RequestPendingOn
            {
            Id = new Guid("eee06c20-2745-4ec4-ab00-7bc1ae03b6af"),
            NameAr = "فريق عمليات رأس المال البشري",
            NameEn = "HC Operation Team",
            PendingOnCode = "HCOperationTeam"
            }, new RequestPendingOn
            {
            Id = new Guid("30809411-7047-41a4-9344-06df51748284"),
            NameAr = "الإدارة العامة للبيانات والتحليل",
            NameEn = "General Department of Data and Analysis",
            PendingOnCode = "GeneralDepartmentDataAnalysis"
            },new RequestPendingOn
            {
                Id = new Guid("a5db70be-8d9d-4e9e-bf94-660507418087"),
                NameAr = "الامتثال للشؤون القانونية",
                NameEn = "Legal Affairs Compliance",
                PendingOnCode = "LegalAffairsCompliance"
            },
            new RequestPendingOn
            {
                Id = new Guid("59fd399d-080d-4393-81dd-8019624c21bf"),
                NameAr = "وكالة رأس المال البشري",
                NameEn = "Human Capital Agency",
                PendingOnCode = "HumanCapitalAgency"
            },
            new RequestPendingOn
            {
                Id = new Guid("d98d14f6-de2b-4583-abec-78857dc1c321"),
                NameAr = "امين مستودع",
                NameEn = "Receiving yard officer/Warehouse Keeper",
                PendingOnCode = "WarehouseKeeper"
            },
            new RequestPendingOn
            {
                Id = new Guid("1a57d7dd-804e-4bcb-a694-3d1f3b7953f6"),
                NameAr = "مدير الادارة الطالبة",
                NameEn = "Requested Department Manager",
                PendingOnCode = "DepartmentManager"
            },
            new RequestPendingOn
            {
                Id = new Guid("d63959dc-a762-4724-88a6-d6b6a9fb3c9e"),
                NameAr = "العضو الفني",
                NameEn = "Technical member",
                PendingOnCode = "TechnicalMember"
            },
            new RequestPendingOn
            {
                Id = new Guid("0bd82986-06ef-43cd-bcb7-c7b6f06470b3"),
                NameAr = "مدير المستودع",
                NameEn = "Warehouse manager",
                PendingOnCode = "WarehouseManager"
            },
            new RequestPendingOn
            {
                Id = new Guid("1113aab7-7273-4215-9895-8126050adebd"),
                NameAr = "المستلم",
                NameEn = "Receiver",
                PendingOnCode = "Receiver"
            },
            //////////////////
            
            new RequestPendingOn
            {
                Id = new Guid("3e78429e-7197-4653-add3-c8a1a2f0336d"),
                NameEn = "Benefit Administration",
                NameAr = "إدارة الفوائد",
                PendingOnCode = "BenefitAdministration"
            },
            new RequestPendingOn
            {
                Id = new Guid("919c5ecb-a729-4799-9e68-359c49a8ae6e"),
                NameEn = "AP Representative",
                NameAr = "ممثل الـAP",
                PendingOnCode = "APRepresentative"
            },
            new RequestPendingOn
            {
                Id = new Guid("674a3f48-6ae8-4307-93fa-4cbc82ec56bb"),
                NameEn = "Department Secretary",
                NameAr = "سكرتير القسم",
                PendingOnCode = "DepartmentSecretary"
            },
            new RequestPendingOn
            {
                Id = new Guid("c2dc5c7e-1564-4b7e-babb-0bf35fd89a45"),
                NameEn = "Department Deputy",
                NameAr = "وكيل القسم",
                PendingOnCode = "DepartmentDeputy"
            },
            new RequestPendingOn
            {
                Id = new Guid("fb7af601-97a5-4239-aeb1-0b2169c80d7e"),
                NameEn = "Assignee User",
                NameAr = "مستخدم معين",
                PendingOnCode = "AssigneeUser"
            },
            new RequestPendingOn
            {
                Id = new Guid("6acfa027-7b9d-4b23-b6c7-322d01b3d09c"),
                NameEn = "Accountant",
                NameAr = "محاسب",
                PendingOnCode = "Accountant"
            },
            new RequestPendingOn
            {
                Id = new Guid("d1e16688-40cc-48b6-85e0-f332fb51e4c2"),
                NameEn = "Treasury Pool",
                NameAr = "تجمع الخزينة",
                PendingOnCode = "Treasury"
            },
            new RequestPendingOn
            {
                Id = new Guid("b3c8c3fd-f21a-4db3-9842-61f8829b79d8"),
                NameEn = "First Approver",
                NameAr = "الموافق الأول",
                PendingOnCode = "FirstApprover"
            },
            new RequestPendingOn
            {
                Id = new Guid("bd03d9e4-b439-473b-bfa4-c102828931b3"),
                NameEn = "Second Approver",
                NameAr = "الموافق الثاني",
                PendingOnCode = "SecondApprover"
            },
            new RequestPendingOn
            {
                Id = new Guid("65faaa11-b64a-4ded-a282-5e7b5a7ef098"),
                NameEn = "Treasury Agent",
                NameAr = "وكيل الخزانة",
                PendingOnCode = "TreasuryAgent"
            },
            new RequestPendingOn
            {
                Id = new Guid("0bb7c803-dc8b-4999-9f7d-420c1d30edc4"),
                NameEn = "Archive Pool",
                NameAr = "تجمع الأرشيف",
                PendingOnCode = "Archive"
            },
            new RequestPendingOn
            {
                Id = new Guid("2f1579bb-66ee-48c5-a7ba-29eecd91780b"),
                NameEn = "CFO Secretary",
                NameAr = "سكرتير الـCFO",
                PendingOnCode = "CFOSecretary"
            },
            new RequestPendingOn
            {
                Id = new Guid("a0b7389e-05f5-495d-ae00-fa4705c12ea4"),
                NameAr = "موظف المشتريات",
                NameEn = "Procurement Employee",
                PendingOnCode = "InvoiceProcurement"
            },
            new RequestPendingOn
            {
                Id = new Guid("5aec488a-4463-40c5-8910-35a1566911a0"),
                NameEn = "Talent and Performance General Manager",
                NameAr = "المدير العام للمواهب",
                PendingOnCode = "TalentPerformanceGM"
            },
            new RequestPendingOn
            {
                Id = new Guid("54abec50-809c-48c3-9547-6be932e075d0"),
                NameEn = "Talent and Performance Team",
                NameAr = "فريق المواهب",
                PendingOnCode = "TalentPerformanceTeam"
            },
            new RequestPendingOn
            {
                Id = new Guid("49d5db52-87c4-46ae-9c98-d927ee255b82"),
                NameEn = "Payroll",
                NameAr = "رواتب",
                PendingOnCode = "Payroll"
            },
            new RequestPendingOn
            {
                Id = new Guid("29897073-512d-47c1-8cc0-10da6be0a40a"),
                NameEn ="Employee Services Specialist",
                NameAr =  "اخصائي خدمات الموظفين",
                PendingOnCode = "EmployeeServicesSpecialist"
            },
            new RequestPendingOn
            {
                Id = new Guid("75fb9d69-167c-406e-bb63-61254ef4d9ac"),
                NameEn = "Senior Safety Security Supervisor",
                NameAr = "مشرف أمن السلامة",
                PendingOnCode = "SeniorSafetySecuritySupervisor"
            },
            new RequestPendingOn
            {
                Id = new Guid("e8bb1051-239a-4b65-82da-7c5a9f7d6525"),
                NameEn = "Enforcement policy and Quality assurance director",
                NameAr = "مدير سياسة الإنفاذ وضمان الجودة",
                PendingOnCode = "EnforcementPolicyQADirector"
            },
            new RequestPendingOn
            {
                Id = new Guid("6d3b996b-855c-4652-90bb-e383e2cae101"),
                NameEn = "Enforcement policy and Quality assurance department",
                NameAr = "قسم سياسة الإنفاذ وضمان الجودة",
                PendingOnCode = "EnforcementPolicyQADepartment"
            },
            new RequestPendingOn
            {
                Id = new Guid("c486cc3c-65f4-452a-9eb5-6ab2864108f0"),
                NameEn= "HR Representative",
                NameAr= "ممثل الموارد البشرية",
                PendingOnCode= "HRRepresentative"

            },new RequestPendingOn
            {
                Id = new Guid("1bd439df-c202-4a78-862e-3266c1508a54"),
                NameEn= "Employee Care Center Manager",
                NameAr= "مدير مركز رعاية الموظفين",
                PendingOnCode= "EmployeeCareCenterManager"

            },new RequestPendingOn
            {
                Id = new Guid("99c68dae-5891-419d-993c-8a7fdce0d230"),
                NameEn= "Legal committee Of Sanctions and  Violations",
                NameAr= "اللجنة القانونية للعقوبات والمخالفات",
                PendingOnCode= "LegalOfSanctionsViolations"

            },new RequestPendingOn
            {
                Id = new Guid("82da8860-60a6-4c26-bca7-96cdb89cd982"),
                NameEn= "HR Service Director",
                NameAr= "مدير خدمة الموارد البشرية",
                PendingOnCode= "HRServiceDirector"

            },
            new RequestPendingOn
            {
                Id = new Guid("6e882764-d246-47cc-af7e-93d71dee7092"),
                NameAr = "موظف رأس المال البشري",
                NameEn = "Human Capital User",
                PendingOnCode = "HCJobDesc"
            },
            new RequestPendingOn
            {
                Id = new Guid("13fdb744-f066-4677-9b15-b5f53e846067"),
                NameAr = "موظف رأس المال البشري",
                NameEn = "Human Capital User",
                PendingOnCode = "HCPositionStruct"
            },
            new RequestPendingOn
            {
                Id = new Guid("de716f79-cda9-4893-b90b-3ec30d5401d9"),
                NameAr = "فريق خدمات رأس المال البشري",
                NameEn = "HR Team",
                PendingOnCode = "HRContinueEducation"
            },
            new RequestPendingOn
            {
                Id = new Guid("e70d6300-5139-4d7e-a9c3-6def76f21747"),
                NameAr = "مجموعة وحدة المعالجة المركزية",
                NameEn = "Central Processing Unit",
                PendingOnCode = "CPUOfficers"
            },
            new RequestPendingOn
            {
                Id = new Guid("d0e571df-1606-4c6c-925a-51790e2a672c"),
                NameAr = "مجموعة وحدة المعالجة المركزية – المستوى الثاني",
                NameEn = "Central Processing Unit Level-1",
                PendingOnCode = "CPUL2Officers"
            },
            new RequestPendingOn
            {
                Id = new Guid("2adb9594-4ef5-4a61-848f-01e78824039a"),
                NameEn= "General Department of Events & Executive Protocol",
                NameAr= "الإدارة العامة للفعاليات والمراسم التنفيذية",
                PendingOnCode= "ProtocolEventmngemnt"

            },
            new RequestPendingOn
            {
                Id = new Guid("95a47d54-e47f-4aad-ad68-8fd82cf662c9"),
                NameEn= "Infrastructure Asset Management Officers",
                NameAr= "مسؤولو إدارة أصول البنية التحتية",
                PendingOnCode= "InfraAssetManagementOfficer"

            },
            new RequestPendingOn
            {
                Id = new Guid("545d5a40-b902-4a27-989c-86aa80ca4e6d"),
                NameEn= "Registration Group",
                NameAr= "مجموعة التسجيل",
                PendingOnCode= "RegistrationOfficers"

            },
            new RequestPendingOn
            {
                Id = new Guid("8335e108-5d82-4472-958b-0d9cd8de85b6"),
                NameAr = "وكيل المحافظ",
                NameEn = "Deputy Governor",
                PendingOnCode = "DeputyGoverner"
            },
            new RequestPendingOn
            {
                Id = new Guid("b9396776-5821-4e84-bd1f-73cc6c75daa5"),
                NameAr = "مدير إدارة الدين",
                NameEn = "Debt Management Director",
                PendingOnCode = "DebtManagementDirector"
            },
            new RequestPendingOn
            {
                Id = new Guid("750f112c-09bb-479b-96ac-8fd61d201ba7"),
                NameAr = "مدير قسم التقسيط والضمانات",
                NameEn = "Installments and Guarantees Manager",
                PendingOnCode = "InstallmentsGuaranteesManager"
            },
            new RequestPendingOn
            {
                Id = new Guid("ffabf5db-edb2-4194-aee9-7ab04b2fda7c"),
                NameAr = "مدير وحدة متابعة وتنفيذ الطلبات ",
                NameEn = "Request Fulfillment Management Unit Head",
                PendingOnCode = "ReqFulfillMngmntUnitHead"
            },
            new RequestPendingOn
            {
                Id = new Guid("c05e9d70-57ea-46eb-bd10-b4fe4fcf8cf4"),
                NameAr = "المشرف",
                NameEn = "Supervisor",
                PendingOnCode = "SeizuresSupervisor"
            },
            new RequestPendingOn
            {
                Id = new Guid("29766fac-c256-4acb-b2d0-32e75008cb1f"),
                NameAr = "المشرف",
                NameEn = "Supervisor",
                PendingOnCode = "SuspensionOfServicesSupervisor"
            },
            new RequestPendingOn
            {
                Id = new Guid("d89b8c94-4db6-497d-928a-298a6e2c9ea3"),
                NameAr = "المشرف",
                NameEn = "Supervisor",
                PendingOnCode = "InstallmentsSupervisor"
            },
            new RequestPendingOn
            {
                Id = new Guid("75dea6a5-97a1-42fa-851b-58c97a48af4e"),
                NameAr = "فريق معالجة الطلبات فوري 1",
                NameEn = "Order processing team immediate 1",
                PendingOnCode = "InsertCancelWarrantPool1"
            },
            new RequestPendingOn
            {
                Id = new Guid("d23b9e50-6b95-4c5e-9215-64527d28d1d2"),
                NameAr = "فريق مراجعة الطلبات )غير فوري +الغاء( 2",
                NameEn = "Reviewing team (Not immediate + Cancel) 2",
                PendingOnCode = "InsertCancelWarrantPool2"
            },
            new RequestPendingOn
            {
                Id = new Guid("00efdbb8-578a-4f47-af0b-7459544f9ba9"),
                NameAr = ")فوري( فريق مراجعة الطلبات",
                NameEn = "Reviewing team (Immediate)",
                PendingOnCode = "FawrySecondPool"
            },
            new RequestPendingOn
            {
                Id = new Guid("6030d52f-a8b4-437d-a476-23b8330cb236"),
                NameAr = "فريق مراجعة الطلبات )غير فوري +الغاء(",
                NameEn = "Reviewing team (Not immediate + Cancel)",
                PendingOnCode = "NotFawrySecondPool"
            },
            new RequestPendingOn
            {
                Id = new Guid("882b5e87-6596-4e76-875c-9e861cbf0217"),
                NameAr = "مجموعة القيود",
                NameEn = "Entries Group",
                PendingOnCode = "EntriesOfficers"
            },
            new RequestPendingOn
            {
                Id = new Guid("1630cd96-d0d3-4eab-a621-959942ddb292"),
                NameAr = "رئيس قسم المعالجة المركزية",
                NameEn = "CPU Section Head",
                PendingOnCode = "CPUSectionHead"
            },
            new RequestPendingOn
            {
                Id = new Guid("4ce17201-19bd-4abc-895b-7c7786d4917a"),
                NameAr = "مدير المعالجة المركزية",
                NameEn = "CPU Director",
                PendingOnCode = "CPUDirector"
            },
            new RequestPendingOn
            {
                Id = new Guid("71bb1d1e-ba65-4052-b945-ab939d32cf76"),
                NameAr = "المدير المباشر لـفريق معالجة الطلبات  1",
                NameEn = "Direct Manager Order processing team 1",
                PendingOnCode = "DirectManagerInsertCancelWarrantPool1"
            },
            new RequestPendingOn
            {
                Id = new Guid("35edd3af-0be5-441e-945d-cfc258d05f74"),
                NameAr = "المدير المباشر لـفريق معالجة الطلبات  2",
                NameEn = "Direct Manager Order processing team 2",
                PendingOnCode = "DirectManagerInsertCancelWarrantPool2"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("312d66da-45b5-4631-bf4d-dcc7ceb8aa30"),
                NameAr = "مدير العمليات الأمنية",
                NameEn = "Security Operations Director",
                PendingOnCode = "SecurityOperationsDirector"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("fb42bddd-823e-44f1-a58c-53f00d480346"),
                NameAr = "مجموعة الأمان عن بعد",
                NameEn = "Remote Security Group",
                PendingOnCode = "RemoteSecurityGroup"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("eb78c17a-ca90-406a-8f29-92c38ce415f7"),
                NameAr = "مجموعة التفتيش و المراقبة",
                NameEn = "Inespection And Control Group",
                PendingOnCode = "InespectionAndControlOfficers"
            },



                new RequestPendingOn
            {
                Id = Guid.Parse("ba4d664e-eb68-402c-a082-561f830f34c8"),
                NameAr = "عمليات التقنية – تسليم الأصول",
                NameEn = "IT Operation – Asset Delivery",
                PendingOnCode = "AssetDeliveryGroup"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("77f4c69b-a956-43c4-88a6-e92d2f4aecf3"),
                NameAr = "إدارة أصول البنية التحتية",
                NameEn = "Infrastructure Asset Management",
                PendingOnCode = "AssetManagementGroup"
            },
             new RequestPendingOn
            {
                Id = Guid.Parse("83631369-75a9-404d-bf61-18ee20164716"),
                NameAr = "نائب المحافظ",
                NameEn = "Vice Governor",
                PendingOnCode = "ViceGovernor"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("ebfd3f35-efc8-4854-aa33-643d030aa630"),
                NameAr = "المدير العام",
                NameEn = "General Manager",
                PendingOnCode = "GeneralManager"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("1417f5d3-3128-4536-a5d7-ad277801c0e1"),
                NameAr = "مدير الادارة",
                NameEn = "Director",
                PendingOnCode = "Director"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("afc71d30-c3c6-4e63-927d-59a0c8842e67"),
                NameAr = "وكيل العمليات",
                NameEn = "Deputy Of Operation",
                PendingOnCode = "DeputyOfOperation"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("b55c9b9c-b601-4ab3-bb2e-6ee5a09d4f23"),
                NameAr = "مدير القسم",
                NameEn = "Section Head",
                PendingOnCode = "SectionHead"
            },
             new RequestPendingOn{
            Id = Guid.Parse("05883fab-5ead-47ee-8c56-9ee8b9d3de65"),
            NameEn = "G & C Team (Level1) - Pool",
            NameAr="فريق الامتثال والحوكمة",
            PendingOnCode= "GCTeam"

            },

             new RequestPendingOn{
            Id = Guid.Parse("2cb1e77f-250b-4355-b87b-9c66b6c75298"),
            NameEn= "Governance Director",
            NameAr= "مدير إدارة الحوكمة",
            PendingOnCode="GCComplianceDirector"

            },
             new RequestPendingOn{
            Id = Guid.Parse("0de5a07b-7477-4563-a130-4bcfc2c6a331"),
            NameEn= "GC General Manager",
            NameAr= "المدير العام",
            PendingOnCode= "GCGeneralManager"

            },

           new RequestPendingOn
            {
                Id = Guid.Parse("7f089300-72c7-4ec4-9f60-f87688cc91eb"),
                NameAr = "مسؤول التدريب",
                NameEn = "LMS Group",
                PendingOnCode = "LMSGroupProCert"
            },
           new RequestPendingOn{
            Id = Guid.Parse("6adc378e-c43e-4e45-a795-fb4961b1d47b"),
            NameEn= "Corporate Social Responsibility Director",
            NameAr= "مدير المسؤولية الاجتماعية للشركات",
            PendingOnCode= "CorporateSocialResponsibilityDirector"
            },
           new RequestPendingOn{
            Id = Guid.Parse("af135e92-c92b-4c4c-8a6e-37071793df9b"),
            NameEn= "Corporate SocialResponsibility Specialist",
            NameAr= "أخصائي المسؤولية الاجتماعية للشركات",
            PendingOnCode= "CorporateSocialResponsibilitySpecialist"
            },

           new RequestPendingOn
             {
               Id = Guid.Parse("4cfd0edb-8804-411a-84d0-35f563c2271c"),
                NameAr = "مدير قسم الرقابة التشغيلية",
                NameEn = "Operational Oversight & Operations Monitoring Section Head",
                PendingOnCode = "OperationalOversightSectionHead"
             },
            new RequestPendingOn
            {
                Id = Guid.Parse("80735b47-7fba-4719-a5e0-deda693829ad"),
                NameAr = "مدير إدارة مراقبة العمليات",
                NameEn = "Operational Oversight Director",
                PendingOnCode = "OperationalOversightDirector"
            },
            new RequestPendingOn
            {
                Id= Guid.Parse("840825bf-a050-4cdb-a6f8-05564927cbe0"),
                NameAr = "موظف مركز الإتصال",
                NameEn = "Call Center Officer",
                PendingOnCode = "CallCenterOfficer"
            },
            new RequestPendingOn
            {
                Id=Guid.Parse("8751c1d9-d6d5-411d-9862-ae79c7bd489e"),
                NameAr = "مشرف مركز الإتصال",
                NameEn = "Call Center Supervisor",
                PendingOnCode = "CallCenterSupervisor"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("cac12181-33b4-4fe4-a79e-686b805900cf"),
                NameAr = "فريق إرسال الإشعارات - الهيئة",
                NameEn = "ZATCA Sending Notification Team",
                PendingOnCode = "ZATCASendingNotificationTeam"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("7c373f5b-6d42-4c66-a1c5-8890592ae1e7"),
                NameAr = "فريق إرسال الإشعارات - الأمانة",
                NameEn = "GSTC Sending Notification Team",
                PendingOnCode = "GSTCSendingNotificationTeam"
            },
            new RequestPendingOn
            {
                Id = Guid.Parse("9d878853-1a44-4891-94e5-379e6a6547ab"),
                NameAr = "مدير عام العمليات المركزية",
                NameEn = "Central Operations General Manager",
                PendingOnCode = "CentralOperationsGM"
            },
            new RequestPendingOn
                {
                  Id = new Guid("7a60aa66-ec4a-4572-b121-6e46fba7713e"),
                  NameAr = "مدير إدارة عناية الموظفين",
                  NameEn = "Employee Care Director",
                  PendingOnCode = "EmployeeCareDirector"
                },
                new RequestPendingOn
                {
                    Id = new Guid("17d1947c-f1ed-4780-a1a4-0dc49fa88a15"),
                    NameAr = "مدير إدارة تدريب الخريجين والمتدربين",
                    NameEn = "Graduates & Interns Training Director",
                    PendingOnCode = "TalentDevelopmentDirector"
                },
                new RequestPendingOn
                { Id = new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                    NameAr = "وكيل المحافظ لرأس المال البشري",
                    NameEn = "Deputy Governor of Human Capital",
                    PendingOnCode = "HCDeputyGovernor"
                },
                new RequestPendingOn{
                    Id = new Guid("c009b2ef-1df5-4c26-8777-64df5577567a"),
                  NameEn= "Committee Representative",

                  NameAr= "ممثل اللجنة",

                  PendingOnCode= "CommitteeRepresentative"

                },
                new RequestPendingOn
                {
                    Id = new Guid("82ada782-0071-4f84-8938-10fc013a05db"),

                      NameEn= "Employee Experience",

                      NameAr="تجربة الموظف",

                     PendingOnCode= "EmployeeExperience"

                 },
                new RequestPendingOn

                {
                    Id = new Guid("2a554125-4f56-4b5a-b616-4770f51bc7c4"),

                      NameEn= "Employee Experience GM",

                      NameAr="المدير العام لإدارة تجربة الموظف",

                      PendingOnCode="EmployeeExperienceGM"

                },
                new RequestPendingOn
                 {
                Id = new Guid("732a1a5e-e65f-45c3-97aa-47aa1aa64680"),
                NameAr = "مدير المدير",
                NameEn = "Manager of Manager",
                PendingOnCode = "ManagerOfManager"
                }, new RequestPendingOn

                {
                Id = new Guid("6460a3f8-7dba-4a53-bc7e-b28572c79537"),
                NameAr = " مدير عام عمليات التشغيل",
                NameEn = "IT Operations General Manager",
                PendingOnCode = "IToperationDirector"
                },
                new RequestPendingOn

                {
                Id = new Guid("6d43b1d3-8504-49d8-8077-0bc2555d6b22"),
                NameAr = " مدير إدارة الشبكات",
                NameEn = "Networks Director",
                PendingOnCode = "NetworkDirector"
                },

               new RequestPendingOn {
                  Id = new Guid("c78fd805-dd7f-4e4d-a972-2ce117960dcf"),
                  NameEn =  "Operational Oversight Section Manager",
                  NameAr = "مدير قسم مراقبة العمليات التشغيلية",
                  PendingOnCode = "OperationalOversightSectionManager"
                },
               new RequestPendingOn{
                    Id=new Guid("9bc8844d-5a09-41a1-8629-b7fcf453a885"),
                    NameAr = "مجموعة مراقبة العمليات",
                    NameEn = "Pool of Operational Oversight",
                    PendingOnCode = "OperationalOversight"
               },
                new RequestPendingOn{
                    Id = new Guid("08ca1a01-b930-475d-89e8-b86adce0ba81"),
                    NameAr = "مجموعة التحليل والتقارير",
                    NameEn = "Pool of Analytics & Reporting",
                    PendingOnCode = "AnalyticsReporting"
                },
                new RequestPendingOn
                {
                    Id = new Guid("f91d54b8-9567-4c0c-986c-a489cf07292c"),
                    NameAr = "مركز التميز لرأس المال البشري",
                    NameEn = "HC Center of Excellence",
                    PendingOnCode = "HCCenterOfExcellence"

                },
                new RequestPendingOn
                {
                    Id = new Guid("d6d83f40-f3bb-491a-a08e-54e72d3a431d"),
                    NameAr = "مساعد المدير",
                    NameEn = "Assistant Director",
                    PendingOnCode = "AssistantDirector"

                },
                new RequestPendingOn
                {
                    Id=new Guid("69323f4a-5d62-4fc0-b108-b5e0a0311333"),
                    NameAr = "خدمات الموظفين لرأس المال البشري",
                    NameEn = "HC Employee Services",
                    PendingOnCode = "HCEmployeeServices"
                },
                new RequestPendingOn
                {
                    Id=new Guid("0ff9ab29-b9ae-4550-b012-d10c5757ffc5"),
                    NameAr = "إدارة المحتوى والهوية والترجمة",
                    NameEn = "Brand Content Management",
                    PendingOnCode = "brandContentManagement"
                },
                new RequestPendingOn
                {
                    Id=new Guid("f07cd37d-b0d2-42a7-9959-5b8859f6c7ec"),
                    NameAr = "أخصائي ترجمة",
                    NameEn = "Brand Content Management Officer",
                    PendingOnCode = "brandContentManagementOfficer"
                },
                new RequestPendingOn
                {
                    Id=new Guid("659aaaff-b53a-4283-b1f9-1f618f502336"),
                    NameAr = "مدير إدارة الترجمة",
                    NameEn = "Translation Management Director",
                    PendingOnCode = "brandContentManagementSectionHead"
                },
                new RequestPendingOn
                {
                    Id = new Guid("7ec3640f-770d-49a1-bab0-74906572956b"),
                    NameAr = "مدير برامج التميز ومراقبة الجودة",
                    NameEn = "Excellence Programs & Quality Monitoring Director",
                    PendingOnCode = "MonitoringQCSeasonedAssociate"
                },
                new RequestPendingOn
                {
                    Id=new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                    NameAr = "أخصائي برامج التميز ومراقبة الجودة",
                    NameEn = "Excellence Programs & Quality Monitoring Specialist",
                    PendingOnCode = "MonitoringQCSeniorSpecialist"
                },
                new RequestPendingOn
                {
                    Id=new Guid("87a0da30-91a0-4fe2-a8f1-0aec3988c2ec"),
                    NameEn = "Internal Communication Department",
                    NameAr = "ادارة التواصل الداخلي",
                    PendingOnCode = "InternalCommunicationDepartment"
                },
                new RequestPendingOn
                {
                    Id=new Guid("45684ef4-9a4c-4798-a930-3b02772549ad"),
                    NameAr = "موظف الخدمات البشرية",
                    NameEn = "HR – Employee",
                    PendingOnCode = "EmptyGroupHROvertime"
                },
                new RequestPendingOn
                {
                    Id=new Guid("e9e8f51a-3e69-44b1-989d-06b4b8928bc5"),
                    NameAr = "فريق إدارة الوصول",
                    NameEn = "Access Management",
                    PendingOnCode = "AccessManagement"
                },
                new RequestPendingOn
                {
                    Id=new Guid("fec12e98-1122-4bc2-bceb-2e45934d91e7"),
                    NameAr = "فريق الأمن السيبرانى",
                    NameEn = "Cyber Security",
                    PendingOnCode = "CyberSecurity"
                },
                new RequestPendingOn
                {
                    Id=new Guid("1f116480-f475-4055-8f3a-17282bb12b57"),
                    NameAr = "المالك التقني للتطبيق",
                    NameEn = "IT Application Owner",
                    PendingOnCode = "ITApplicationOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("848c796b-bede-4503-9760-0800ca11a9f9"),
                    NameAr = "فريق التنفيذ",
                    NameEn = "Execution Team",
                    PendingOnCode = "ExecutionTeam"
                },
                new RequestPendingOn
                {
                    Id=new Guid("0b0cacf9-32f3-473f-93e1-894b36f76660"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "BusinessApplicationOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("fadabdab-032f-4bc3-a6d5-afc7beae7a65"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "MurasalatAppBusinessOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("9d31ddea-ba5f-47e2-8dd8-1ad06cd9e6b4"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "ERPAppBusinessOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("43bbf81f-707a-4234-8948-adb344d0c5ff"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "OpenTextAppBusinessOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("1f91bf63-6ada-4e16-885f-8912b4969ca2"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "NEPRASAppBusinessOwner"
                },
                new RequestPendingOn
                {
                    Id=new Guid("b47dbfb4-63f6-4117-ac25-fa9618d0afd9"),
                    NameAr = "صاحب التطبيق",
                    NameEn = "Business Application Owner",
                    PendingOnCode = "AfsahAppBusinessOwner"
                },
                new RequestPendingOn
                {
                    Id = new Guid("0d9d145e-1be7-4a33-b087-4996bd6f1f41"),
                    NameAr = "مدير إدارة مراقبة العمليات",
                    NameEn = "Operational Oversight & Operations Monitoring Director",
                    PendingOnCode = "OperationOversightAndMonitorDirector"
                },
                    new RequestPendingOn
                {
                    Id = new Guid("BCE16678-E57A-4D9E-A7BF-66EFB4BD39DC"),
                    NameAr = "وحدة صيانة المرافق",
                    NameEn = "Facility Maintenance Unit",
                    PendingOnCode = "FacilityMaintenanceUnit"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("DB0FE1E8-1BB0-4A85-81C3-09022700B797"),
                    NameAr = "مشرف المرافق",
                    NameEn = "Facility supervisor",
                    PendingOnCode = "FacilitySupervisor"
                },

                  new RequestPendingOn
                {
                    Id = new Guid("391dfb30-943b-463e-85db-b113c6de53e2"),
                    NameAr = "خبير التطور الوظيفي والمواهب ",
                    NameEn = "Career & Development Expert",
                    PendingOnCode = "CareerDevelopmentExpert"


                },

                    new RequestPendingOn
                {
                    Id = new Guid("ce0b6655-b700-4dbb-8e3c-6ed07ff4ebaa"),
                    NameAr = "مدير إدارة التطور الوظيفي والمواهب ",
                    NameEn = "Career & Talent Development Director",
                    PendingOnCode = "CareerDevelopmentDirector"
                },
                         new RequestPendingOn
                {
                    Id = new Guid("713d26be-fd09-4776-8668-886831bfedb6"),
                    NameAr = "مدير عام المواهب والأداء الوظيفي ",
                    NameEn = "Talent & Performance General Manager",
                    PendingOnCode = "TalentPerformanceGeneralManager"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("3291B8F0-3C83-4C42-88A5-2987F644F6C8"),
                    NameAr = "موافقة الأمن والسلامة",
                    NameEn = "Safety and security approvers",
                    PendingOnCode = "SafetyAndSecurityApprovers"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("f577e0a4-f0c7-496c-af3b-537851e9476a"),
                    NameAr = "مشرفي التحقيقات",
                    NameEn = "Investigation supervisors",
                    PendingOnCode = "InvestigationSupervisors"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("ed3cef99-da30-49d5-9320-49400cb5e335"),
                    NameAr = "محققي البلاغات",
                    NameEn = "Report Investigators",
                    PendingOnCode = "InspectionAndControlOfficers"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("53ea6429-aa1a-4564-b4de-bdbda583d610"),
                    NameAr = "مدير قسم البلاغات",
                    NameEn = "Director of Communications Department",
                    PendingOnCode = "SectionHeadOfReports"
                },
                 new RequestPendingOn
                {
                    Id = new Guid("721aaa37-77aa-4e5f-a6f2-c0c7f6f9e5a4"),
                    NameAr = "رأس المال البشري",
                    NameEn = "HR operation",
                    PendingOnCode = "HROperation"
                },
            new RequestPendingOn{
                Id = new Guid("5b60c169-cf73-4ba2-8fff-e68cdb2d07f3"),
              NameEn= "General Manager",
              NameAr= "المدير العام",
              PendingOnCode= "GM"
            },
               new RequestPendingOn{
                Id = new Guid("e18753a2-f170-4f54-813a-b4a41fec54a6"),
              NameEn= "IR Approval",
              NameAr= "معتمد",
              PendingOnCode= "IRApproval"
            },
               new RequestPendingOn{
                Id = new Guid("877ce152-42c3-46ab-b276-da84beea4676"),
              NameEn= "Security Team",
              NameAr= "فريق الأمن",
              PendingOnCode= "SecurityOperationTeam"
            },
               new RequestPendingOn{
                Id = new Guid("475ba07f-fdfc-48e0-9c7c-2ead74da52a1"),
              NameEn= "Threat Intelligence Manager",
              NameAr= "مدير اكتشاف التهديدات",
              PendingOnCode= "ThreatIntelligenceManager"
            },
               new RequestPendingOn{
                Id = new Guid("29542ccd-7c83-4a56-869f-301d504aa2ae"),
              NameEn= "Responsible Team",
              NameAr= "الفريق المسؤول",
              PendingOnCode= "SystemTeam"
            },
               new RequestPendingOn{
                Id = new Guid("a46935dc-4cee-42a1-97ba-4797c534b335"),
              NameEn= "Responsible Team",
              NameAr= "الفريق المسؤول",
              PendingOnCode= "HelpDeskTeam"
            },
               new RequestPendingOn{
                Id = new Guid("3e411dbe-0d90-498d-b51b-28b1e0cf69f2"),
              NameEn= "Responsible Team",
              NameAr= "الفريق المسؤول",
              PendingOnCode= "SecurityOperationsTeam"
            },
               new RequestPendingOn{
                Id = new Guid("a0777eef-5024-4e74-834b-077c79a343c0"),
              NameEn= "Responsible Team",
              NameAr= "الفريق المسؤول",
              PendingOnCode= "NetworkTeam"
            },
               new RequestPendingOn{
                Id = new Guid("2b80ae8e-4663-4d69-bf75-33677157a203"),
              NameEn= "Responsible Team",
              NameAr= "الفريق المسؤول",
              PendingOnCode= "IAMTeam"
            },
               new RequestPendingOn{
                Id = new Guid("f4343965-3fa1-486f-bb43-123dcbd218e4"),
              NameEn= "Responsible Team Manager",
              NameAr= "مدير الفريق المسؤول",
              PendingOnCode= "SystemTeamManager"
            },
               new RequestPendingOn{
                Id = new Guid("192ebf8c-31ad-446d-ae3c-c90e031c49f8"),
              NameEn= "Responsible Team Manager",
              NameAr= "مدير الفريق المسؤول",
              PendingOnCode= "HelpDeskTeamManager"
            },
               new RequestPendingOn{
                Id = new Guid("3830bd46-5ecd-4c62-a68e-b3f4990d7ebd"),
              NameEn= "Responsible Team Manager",
              NameAr= "مدير الفريق المسؤول",
              PendingOnCode= "SecurityOperationsTeamManager"
            },
               new RequestPendingOn{
                Id = new Guid("fcebd1d9-6bd5-4b17-926b-4409bea43579"),
              NameEn= "Responsible Team Manager",
              NameAr= "مدير الفريق المسؤول",
              PendingOnCode= "NetworkTeamManager"
            },
               new RequestPendingOn{
                Id = new Guid("cb2df5ce-8ae4-41ce-a6c5-fa5cbe16516e"),
              NameEn= "Responsible Team Manager",
              NameAr= "مدير الفريق المسؤول",
              PendingOnCode= "IAMTeamManager"
            },
                 new RequestPendingOn
            {
                Id = new Guid("3646860f-4b6d-473e-92dc-08dad82de07b"),
                NameAr = "وكيل المحافظ",
                NameEn = "Deputy Governor",
                PendingOnCode = "DeputyGov"
            },

              new RequestPendingOn
            {
                Id = new Guid("65dda871-e7f2-4f4d-ab7a-c6679e068c8f"),
                NameAr = "إدارة المالية",
                NameEn = "Accounting",
                PendingOnCode = "AccountingTeam"
            },
                new RequestPendingOn
            {
                Id = new Guid("ac271f2e-1a00-4e6c-b8d4-b677f1b87bd5"),
                NameAr = "إدارة المواهب",
                NameEn = "Talent Management",
                PendingOnCode = "TalentManagement"
            },
                new RequestPendingOn
            {
                Id = new Guid("453b9020-f301-46b3-a924-f531f7ab4d8d"),
                NameAr = "إدارة أمن تكنولوجيا المعلومات",
                NameEn = "IT Clearance - Security",
                PendingOnCode = "SecurityParallel"
            },
                new RequestPendingOn
            {
                Id = new Guid("b8fcad6b-a7d0-4760-933d-10bac1c7ee13"),
                NameAr = "إدارة الاصول",
                NameEn = "IT Clearance - Asset Management",
                PendingOnCode = "AssetMngmntParallel"
            },
                new RequestPendingOn
            {
                Id = new Guid("9a9d5e21-e72b-484f-8ca3-0642f82e6d83"),
                NameAr = "إدارة الشبكات",
                NameEn = "IT Clearance - Network",
                PendingOnCode = "NetworkParallel"
            },
                   new RequestPendingOn
            {
                Id = new Guid("4d378670-051f-4d07-b5d0-92554aa16374"),
                NameAr = "التأمين الطبي",
                NameEn = "Health Insurance",
                PendingOnCode = "HealthInsurance"
            },
                     new RequestPendingOn
            {
                Id = new Guid("132de68d-3d4d-4f5a-a39e-359f49ff353a"),
                NameAr = "التأمينات الاجتماعية",
                NameEn = "Gosi",
                PendingOnCode = "Gosi"
            },
             new RequestPendingOn
            {
                Id = new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"),
                NameAr = "فريق نهاية الخدمة",
                NameEn = "End service team",
                PendingOnCode = "EndServiceTime"
            },
             new RequestPendingOn
            {
                Id = new Guid("22e9dcd6-6ed6-4c54-8543-a56031bcff44"),
                NameAr = " إدارة الأمن والسلامة",
                NameEn = "Safety and Security",
                PendingOnCode = "SafetyAndSecurity"
            },
             new RequestPendingOn
            {
                Id = new Guid("693a0b35-e142-4cf9-8cb1-0d0e39eed482"),
                NameAr = "فريق ماليات الرحلات",
                NameEn = "Payroll Airline Team",
                PendingOnCode = "PayrollAirline"
             },
             new RequestPendingOn
            {
                Id = new Guid("bdc065e3-fe0a-4b52-a65b-2bc6f90fb6f9"),
                NameAr = "مدير الإدارة",
                NameEn = "Academy Director",
                PendingOnCode = "AcademyDirector"
             },
             new RequestPendingOn
            {
                Id = new Guid("97e93135-1730-4e15-97ca-b292016ad0c5"),
                NameAr = "أخصائي التعلم والتطوير",
                NameEn = "Learning & Development Specialist",
                PendingOnCode = "AcademySpecialist"
             },
             new RequestPendingOn
            {
                Id = new Guid("0b601b8b-9147-4c52-849e-c0a54e326eca"),
                NameAr = "مدير عام تطوير العمليات",
                NameEn = "Operations Improvement General Manager",
                PendingOnCode = "OperationsImprovementGM"
             },

              new RequestPendingOn
            {
                Id = new Guid("929e89ee-de9f-419d-823e-7303d031b261"),
                NameAr = "فريق طلبات التغيير",
                NameEn = "Demand Team",
                PendingOnCode = "DemandTeam"
             },
                new RequestPendingOn
            {
                Id = new Guid("ecdb6d59-be9c-449d-a934-b31c6c24bd97"),
                NameAr = "المدير المباشر ",
                NameEn = "Line Manager",
                PendingOnCode = "LineManager"
             },
                new RequestPendingOn
            {
            Id = new Guid("3899fe57-64a1-4a90-b9b3-2c5be8aa83e4"),
            NameAr = "موظف رأس المال البشري",
            NameEn = "Human Capital Officer",
            PendingOnCode = "HumanCapitalOfficer"
            },
            new RequestPendingOn
            {
            Id = new Guid("4f72128d-db2f-438f-a284-422bf85d1480"),
            NameAr = "وكيل محافظ رأس المال البشري",
            NameEn = "Deputy Governor of Human Capital Department",
            PendingOnCode = "DeputyGovernorHCDepartment"
            },
            new RequestPendingOn
            {
            Id = new Guid("ae6911c7-c7f7-4cf4-aeca-c3137e35373a"),
            NameAr = "مدير عمليات رأس المال البشري",
            NameEn = "Human Capital Operational Manager",
            PendingOnCode = "HCOperationalManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b908952-a005-41d4-a364-794990158915"),
            NameAr = "إدارة تطوير الكفاءات",
            NameEn = "Competency Development Management",
            PendingOnCode = "CompetencyDevManagement"
            },
            new RequestPendingOn
            {
              Id=new Guid("1c38b3fa-f528-4812-8271-6c19a718bdb1"),
              NameAr = "أخصائي إدارة المرافق",
              NameEn = "Facilities Management Specialist",
              PendingOnCode = "FacilitiesManagementSpecialist"
            },
            new RequestPendingOn
            {
              Id=new Guid("cf02d673-1d0c-4ca6-ae18-abdbc1c4eb1f"),
              NameAr = "إدارة الممتلكات",
              NameEn = "Properties Management",
              PendingOnCode = "PropertiesManagement"
            },
            new RequestPendingOn
            {
              Id=new Guid("7a787a3e-a280-4bd8-9a98-aead93d29cdf"),
              NameAr = "إدارة الأمن والسلامة",
              NameEn = "Safety & Security Management",
              PendingOnCode = "SafetyAndSecurityManagement"
            },
            new RequestPendingOn
            {
              Id=new Guid("a837042f-aaf1-457e-8643-e92edf41783b"),
              NameAr = "مدير إدارة الإستقطاب و التقييم",
              NameEn = "Sourcing And Assessing Director",
              PendingOnCode = "SourcingAndAssessingDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("8a54485f-26bd-4fea-9249-bbabba73c53b"),
              NameAr = "مدير إدارة التعويضات",
              NameEn = "Compensation Director",
              PendingOnCode = "CompensationDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("2caff438-4fed-4907-a6fc-f4e3396d17de"),
              NameAr = "مدير عام المواهب",
              NameEn = "Talent General Director",
              PendingOnCode = "TalentGeneralDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("002516ef-9bc6-432c-8b3b-d221861640ee"),
              NameAr = "المحافظ",
              NameEn = "Governor",
              PendingOnCode = "Governor"
            },
            new RequestPendingOn
            {
              Id=new Guid("fc5886ee-d81c-4e83-bb5a-bf939f867020"),
              NameAr = "نائب المحافظ",
              NameEn = "Deputy Governor",
              PendingOnCode = "DeputyGovernorJobOffer"
            },
            new RequestPendingOn
            {
              Id=new Guid("e0bfe794-4762-44ad-8212-f51933fea146"),
              NameAr = "مكتب البيانات",
              NameEn = "Data management Office",
              PendingOnCode = "DataOfficer"
            },
            new RequestPendingOn
            {
              Id=new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"),
              NameAr = "مالك البيانات",
              NameEn = "Data Owner",
              PendingOnCode = "DataOwner"
            },
            new RequestPendingOn
            {
              Id=new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"),
              NameAr = "ذكاء الأعمال",
              NameEn = "Business intelligence",
              PendingOnCode = "AdvancedAnalytics"
            },
            new RequestPendingOn
            {
              Id=new Guid("cea0cb15-cc0b-40dc-812d-fef45e9ebe02"),
              NameAr = "الإدارة القانونية",
              NameEn = "Legal Department",
              PendingOnCode = "LegalDepartment"
            },
            new RequestPendingOn
            {
              Id=new Guid("badd32ec-e295-45e5-936c-14aedcf9c9d0"),
              NameAr = "استراتيجية الشراكات",
              NameEn = "Strategic Partnerships",
              PendingOnCode = "StrategicPartnerships"
            },
            new RequestPendingOn
            {
              Id=new Guid("36100da9-8217-4469-9ef1-3768eb2f552c"),
              NameAr = " 1 الموافقة على طلب الشراء",
              NameEn = "PR Approver 1",
              PendingOnCode = "PRApprover1"
            },
            new RequestPendingOn
            {
              Id=new Guid("5d95102b-e442-4a16-8d1c-347df1c7a389"),
              NameAr = " 2 الموافقة على طلب الشراء",
              NameEn = "PR Approver 2",
              PendingOnCode = "PRApprover2"
            },
            new RequestPendingOn
            {
              Id=new Guid("964e179f-cb6e-4d80-b816-e1a1d3fff05b"),
              NameAr = " 3 الموافقة على طلب الشراء",
              NameEn = "PR Approver 3",
              PendingOnCode = "PRApprover3"
            },
            new RequestPendingOn
            {
              Id=new Guid("5193a193-cccf-4931-bd66-52498d985f49"),
              NameAr = " 4 الموافقة على طلب الشراء",
              NameEn = "PR Approver 4",
              PendingOnCode = "PRApprover4"
            },
            new RequestPendingOn
            {
              Id=new Guid("0734a936-2e96-43ba-825e-26787c1de035"),
              NameAr = " 5 الموافقة على طلب الشراء",
              NameEn = "PR Approver 5",
              PendingOnCode = "PRApprover5"
            },
            new RequestPendingOn
            {
              Id=new Guid("4a8bf2f3-c5ef-42cc-89e6-ef3d5e104e67"),
              NameAr = " 6 الموافقة على طلب الشراء",
              NameEn = "PR Approver 6",
              PendingOnCode = "PRApprover6"
            },
            new RequestPendingOn
            {
              Id=new Guid("1b19dbb6-51d2-401e-85b7-afbcdcb8f0e8"),
              NameAr = " 1 الموافقة على أمر الشراء",
              NameEn = "PO Approver 1",
              PendingOnCode = "POApprover1"
            },
            new RequestPendingOn
            {
              Id=new Guid("2012413a-3534-4d06-9dd3-957f83549549"),
              NameAr = " 2 الموافقة على أمر الشراء",
              NameEn = "PO Approver 2",
              PendingOnCode = "POApprover2"
            },
            new RequestPendingOn
            {
              Id=new Guid("af489200-dcc0-4ca7-ac43-3c602a7b5880"),
              NameAr = " 3 الموافقة على أمر الشراء",
              NameEn = "PO Approver 3",
              PendingOnCode = "POApprover3"
            },
            new RequestPendingOn
            {
              Id=new Guid("cd0d18b8-896e-4327-9e9d-d4cc3f0b042c"),
              NameAr = " 4 الموافقة على أمر الشراء",
              NameEn = "PO Approver 4",
              PendingOnCode = "POApprover4"
            },
            new RequestPendingOn
            {
              Id=new Guid("0bfdecbf-85c6-4c4e-8650-2c43169ac123"),
              NameAr = " 5 الموافقة على أمر الشراء",
              NameEn = "PO Approver 5",
              PendingOnCode = "POApprover5"
            },
            new RequestPendingOn
            {
              Id=new Guid("b4582e29-8f31-47fd-b503-28112126e3d1"),
              NameAr = " 6 الموافقة على أمر الشراء",
              NameEn = "PO Approver 6",
              PendingOnCode = "POApprover6"
            },
            new RequestPendingOn
            {
              Id=new Guid("19a1dd77-9dae-4b24-bcb0-f8ae2753d93b"),
              NameAr = "مجمع إدارة الأسطول",
              NameEn = "The Pool of Fleet Management",
              PendingOnCode = "FleetManagement"
            },
            new RequestPendingOn
            {
              Id=new Guid("c692acc9-0446-472f-8c33-0baecb1d9b75"),
              NameAr = "أخصائي أول تخطيط المشتريات",
              NameEn = "Procurement Planning Senior Specialist",
              PendingOnCode = "ProcurementPlanningSeniorSpecialist"
            },
            new RequestPendingOn
            {
              Id=new Guid("c3ad76f6-4739-46cc-8513-600247d95e40"),
              NameAr = "قسم التدريب ES",
              NameEn = "ES Training Section",
              PendingOnCode = "ESTrainingSection"

            },
            new RequestPendingOn
            {
              Id=new Guid("3982b2a3-72ef-4710-8423-515ffcb67b96"),
              NameAr = "مدير قسم المكافآت الشاملة و إدارة المواهب",
              NameEn = "Total rewards and talent management section manager",
              PendingOnCode = "TotalRewardsAndTalentManagementSectionManager"

            },
            new RequestPendingOn
            {
              Id=new Guid("3a94d9ab-d706-462d-8eb1-a29b96e2d5ca"),
              NameAr = "نائب المحافظ للشؤون القانونية",
              NameEn = "Vice Governor for Legal Affairs",
              PendingOnCode = "ViceGovernorforLegalAffairsHRPolicy"

            },
            new RequestPendingOn
            {
              Id=new Guid("617b24a4-587f-474c-8885-359a83f7a2a8"),
              NameAr = "مدير إدارة التشريعات والسياسات الضريبية",
              NameEn = "Tax policy & legislative Affairs Director",
              PendingOnCode = "TaxPolicyAndLegislationAffairsDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("469a758a-95c5-4c07-bed0-49fe8eab1ac0"),
              NameAr = "باحث سياسات وتشريعات",
              NameEn = "Policy and legislation Researcher",
              PendingOnCode = "PolicyAndLegislationResearcher"
            },
            new RequestPendingOn
            {
              Id=new Guid("4b3b4558-19ba-4f20-9bde-c7c93cf1f3c0"),
              NameAr = "فريق تنفيذ ذكاء الأعمال",
              NameEn = "BI Execution Team",
              PendingOnCode = "BIExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("4c63f17d-59df-40b9-9a27-46d846cffdd5"),
              NameAr = "فريق تنفيذ EPM",
              NameEn = "EPM Execution Team",
              PendingOnCode = "EPMExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("51e3a5ef-f1f1-40d5-be53-77a3d4d7a394"),
              NameAr = "فتح فريق تنفيذ النص",
              NameEn = "OPEN TEXT Execution Team",
              PendingOnCode = "OPENTEXTExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("f6b2d560-9cbd-4753-8a3e-e457aa81c819"),
              NameAr = "فريق تنفيذ سبلاس",
              NameEn = "SPLUS Execution Team",
              PendingOnCode = "SPLUSExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("d4e456b1-9bfb-469c-8ab4-adc3e54e0d56"),
              NameAr = "فريق تنفيذ BPM",
              NameEn = "BPM Execution Team",
              PendingOnCode = "BPMExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("bf2dac22-b9ad-428e-978b-ee850e8b2739"),
              NameAr = "فريق التنفيذ الإداري",
              NameEn = "BORAD MANAGEMENT Execution Team",
              PendingOnCode = "BORADMANAGEMENTExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("b26537fd-e3cc-4bae-97f1-ba4eef376cf5"),
              NameAr = "فريق تنفيذ عقد ساس الذكي",
              NameEn = "SAS SMART CONTRACT ExecutionTeam",
              PendingOnCode = "SASSMARTCONTRACTExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("164a014a-cfc5-4af0-acef-c5013002000a"),
              NameAr = "فريق التنفيذ",
              NameEn = "SAS ExecutionTeam",
              PendingOnCode = "SASExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("a191e2c7-c647-4aa1-b356-87c3ff0e0aa2"),
              NameAr = "فريق تنفيذ استفسار مؤسسة سما",
              NameEn = "SAMA INQUIRY ExecutionTeam",
              PendingOnCode = "SAMAINQUIRYExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("9267419e-9a55-40d2-88cd-d36d98de3148"),
              NameAr = "فريق تنفيذ إفصاح",
              NameEn = "AFSAH ExecutionTeam",
              PendingOnCode = "AFSAHExecutionTeam"
            },
            //new RequestPendingOn
            //{
            //  Id=new Guid("e3eb881e-2ad6-446d-bdb1-fbb4ed8bf973"),
            //  NameAr = "فريق التنفيذ NEBRAS",
            //  NameEn = "NEBRAS ExecutionTeam",
            //  PendingOnCode = "NEBRASExecutionTeam"
            //},
            new RequestPendingOn
            {
              Id=new Guid("65044411-eeec-452e-a180-4e7eec028b82"),
              NameAr = "فريق التنفيذ إيراد",
              NameEn = "ERAD ExecutionTeam",
              PendingOnCode = "ERADExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("ef6df088-9b01-4402-80e1-49b8f32c5680"),
              NameAr = "فريق تنفيذ DPP",
              NameEn = "DPP ExecutionTeam",
              PendingOnCode = "DPPExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("5137b59d-8dd0-4372-8fc2-31f2f65e53d7"),
              NameAr = "فريق التنفيذ RETT",
              NameEn = "RETT ExecutionTeam",
              PendingOnCode = "RETTExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("260f70fa-153f-4103-aae4-7423fd4b059e"),
              NameAr = "فريق تنفيذ الفاتورة الإلكترونية",
              NameEn = "E INVOICE ExecutionTeam",
              PendingOnCode = "EINVOICEExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("77ca4bd6-412d-4040-b9b4-94d50988d14e"),
              NameAr = "فريق تنفيذ MLSD",
              NameEn = "MLSD ExecutionTeam",
              PendingOnCode = "MLSDExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("3c8bb7da-a170-4248-8995-f150d1c2f8db"),
              NameAr = "مدير تطوير وتحسين الأعمال",
              NameEn = "Business Dev And Improvement Director",
              PendingOnCode = "BusinessDevAndImprovementDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("3e114a66-9d3a-4afd-9783-1ce7b5fa2981"),
              NameAr = "مشرف تطوير وتحسين الأعمال",
              NameEn = "Business Dev And Improvement Supervisor",
              PendingOnCode = "BusinessDevAndImprovementSupervisor"
            },
            new RequestPendingOn
            {
              Id=new Guid("9e2aaaff-d927-4865-866c-bae4654b8f6d"),
              NameAr = "فريق تطوير وتحسين الأعمال",
              NameEn = "Business Dev And Improvement Team",
              PendingOnCode = "BusinessDevAndImprovementTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("d8dd7cb3-aa8b-4128-8fe5-b5b9b8042e28"),
              NameAr = "أخصائي تدريب الخريجين والمتدربين",
              NameEn = "Graduate and Interns Training Officer",
              PendingOnCode = "GraduateandInternsTrainingOfficer"
            },
            new RequestPendingOn
            {
              Id=new Guid("091e898e-bf12-487e-bae0-d78b870cc969"),
              NameAr = "مدير إدارة تدريب الخريجين والمتدربين",
              NameEn = "Graduate and Interns Training Director",
              PendingOnCode = "GraduateandInternsTrainingDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("b504c2f2-c46d-48dd-9c51-59f5e942bd90"),
              NameAr = "مدير عام أكاديمية الزكاة والضريبة والجمارك",
              NameEn = "ZATCA Academy General Manager",
              PendingOnCode = "ZATCAAcademyGeneralManager"
            },
             new RequestPendingOn
            {
              Id=new Guid("72995b9d-2c8d-4cf1-9a47-4d88f34eacb9"),
              NameAr = "فريق تخطيط القوى العاملة",
              NameEn = "OD Team",
              PendingOnCode = "ODTeam"
            },
              new RequestPendingOn
            {
              Id=new Guid("04bbbbdf-69e5-43db-a859-020576c901d3"),
              NameAr = "مدير ادارة تخطيط القوى العاملة",
              NameEn = "OD Director",
              PendingOnCode = "ODDirector"
            },
              new RequestPendingOn
            {
              Id=new Guid("19497bb6-352f-49d3-9f25-5c5edcb6312a"),
              NameAr = "فريق التعويضات",
              NameEn = "Compensation Team",
              PendingOnCode = "CompensationTeam"
            },
              new RequestPendingOn
            {
              Id=new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"),
              NameAr = "فريق التدوير",
              NameEn = "Mobility Specialist",
              PendingOnCode = "MobilityTeam"
            },
              new RequestPendingOn
            {
              Id=new Guid("42e4ebc5-d0cd-40ef-9875-6fc3375a69bb"),
              NameAr = "مدير التدوير",
              NameEn = "Mobility Director",
              PendingOnCode = "MobilityDirector"
            },
              new RequestPendingOn
            {
              Id=new Guid("bbe56cdc-133f-4c64-8366-c0a4ce0ec6fc"),
              NameAr = "مدير شركاء الاعمال",
              NameEn = "HRBP Director",
              PendingOnCode = "HRBPDirector"
            },
            new RequestPendingOn
            {
              Id=new Guid("22b5cf60-8254-4b08-a6ba-7fe3857d6b01"),
              NameAr = "قسم دعم التطبيقات",
              NameEn = "Application Support Department",
              PendingOnCode = "ApplicationSupportDept"
            },
            new RequestPendingOn
            {
              Id=new Guid("8ab61986-e031-4eb5-84db-242125e30e4a"),
              NameAr = "صلاحيات نظام ساب",
              NameEn = "SAP Authorization",
              PendingOnCode = "SAPAuthorization"
            },
            new RequestPendingOn
            {
              Id=new Guid("81243a0f-8dc5-4fb5-8972-10ed63ea9455"),
              NameAr = "عمليات الموارد البشرية",
              NameEn = "HR Operations",
              PendingOnCode = "HROperations"
            },
            new RequestPendingOn
            {
              Id=new Guid("69a5f800-86a7-405c-b17a-fa2703c9b2a2"),
              NameAr = "فريق تنفيذ الدردشة الحية",
              NameEn = "LIVE CHAT Execution Team",
              PendingOnCode = "LIVECHATExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("fe806b73-3dbe-4b28-bfe6-31ff22b89993"),
              NameAr = "فريق الزكاة التنفيذي",
              NameEn = "ZAKATY Execution Team",
              PendingOnCode = "ZAKATYExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("98be0631-a7f5-4950-aea7-71de45a0824e"),
              NameAr = "استفسار فريق التنفيذ في البوابة",
              NameEn = "INQUIRY PORTAL EXECITION TEAM",
              PendingOnCode = "INQUIRYPORTALEXECITIONTEAM"
            },
            new RequestPendingOn
            {
              Id=new Guid("4531d783-7462-4933-9f37-5593649b160b"),
              NameAr = "GREETER Execution Team",
              NameEn = "GREETER Execution Team",
              PendingOnCode = "GREETERExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("e5f39262-3f5e-4419-9333-dd67924b1974"),
              NameAr = "GSTC Execution Team",
              NameEn = "GSTC Execution Team",
              PendingOnCode = "GSTCExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("720ba1dc-597b-4cfd-b9bf-896ec38c631a"),
              NameAr = "CHATBOT Execution Team",
              NameEn = "CHATBOT Execution Team",
              PendingOnCode = "CHATBOTExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("367c2028-991a-423b-aa06-3f50b1a85df2"),
              NameAr = "VOC Execution Team",
              NameEn = "VOC Execution Team",
              PendingOnCode = "VOCExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("5ce96753-29a2-4f57-9d9c-e65549884c08"),
              NameAr = "FATCA PORTAL EXECITION TEAM",
              NameEn = "FATCA PORTAL EXECITION TEAM",
              PendingOnCode = "FATCAExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("8fef18fa-1683-4948-b3c1-6d4fc1e4b64d"),
              NameAr = "SMS Execution Team",
              NameEn = "SMS Execution Team",
              PendingOnCode = "SMSExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("5207c5b4-e569-49a5-b33f-9e3b652b5aa6"),
              NameAr = "فريق تنفيذ المرسلات",
              NameEn = "MURASALAT Execution Team",
              PendingOnCode = "MURASALATExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("171fb82f-81c6-499f-aa73-e1d6fa750224"),
              NameAr = "WEBEX PORTAL EXECITION TEAM",
              NameEn = "WEBEX EXECITION TEAM",
              PendingOnCode = "WEBEXExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("94fe0e23-8d03-4d62-a66f-a8598497dc6d"),
              NameAr = "SPLUNK Execution Team",
              NameEn = "SPLUNK Execution Team",
              PendingOnCode = "SPLUNKExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("a83e1751-ac29-461e-a773-371527c96d4d"),
              NameAr = "MICROSOSFT TEAMS Execution Team",
              NameEn = "MICROSOSFT TEAMS Execution Team",
              PendingOnCode = "MICROSOSFTTEAMSExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("1d689ca6-ff78-4855-8081-82cf4ae3efc8"),
              NameAr = "BEGA EXECITION TEAM",
              NameEn = "BEGA EXECITION TEAM",
              PendingOnCode = "BEGAExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("184eb42a-80b9-41b1-9e0c-76b93fff5a03"),
              NameAr = "ERADECC Execution Team",
              NameEn = "ERADECC Execution Team",
              PendingOnCode = "ERADECCExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("e1e574f2-d887-4aca-b4ea-f45504b091ce"),
              NameAr = "FAHES Execution Team",
              NameEn = "FAHES Execution Team",
              PendingOnCode = "FAHESExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("c151e3ed-de47-4ad2-837d-5e02615aea8d"),
              NameAr = "REMEDY ITSML EXECITION TEAM",
              NameEn = "REMEDY ITSM EXECITION TEAM",
              PendingOnCode = "REMEDYITSMExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("c4d2972a-71fa-4e80-ace3-d2458eb1430e"),
              NameAr = "SAHEL Execution Team",
              NameEn = "SAHEL Execution Team",
              PendingOnCode = "SAHELExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("72dee67b-966e-491d-a72b-bc4f59c0b397"),
              NameAr = "SAHL Execution Team",
              NameEn = "SAHL Execution Team",
              PendingOnCode = "SAHLExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("5a3c05f6-711f-4e01-b4b0-ed52d42190b5"),
              NameAr = "CRM PORTAL EXECITION TEAM",
              NameEn = "CRM PORTAL EXECITION TEAM",
              PendingOnCode = "CRMExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("d750dcd9-cdba-4b7e-8ea7-d89cb53d9897"),
              NameAr = "SMS Execution Team",
              NameEn = "SMS Execution Team",
              PendingOnCode = "SAPERPExecutionTeam"
            },
            new RequestPendingOn
            {
              Id=new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"),
              NameAr = "لجنة التقييم",
              NameEn = "Evaluation Committee",
              PendingOnCode = "InterviewPanel"
            }, new RequestPendingOn
            {
              Id=new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"),
              NameAr = "أكاديمية الزكاة",
              NameEn = "Zatca Academy",
              PendingOnCode = "ZATCAAcademy"
            }, new RequestPendingOn
            {
              Id=new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"),
              NameAr = "شريك الأعمال لرأس المال البشري",
              NameEn = "HR Business Partner",
              PendingOnCode = "EMSHRBusinessPartner"
            }, new RequestPendingOn
            {
              Id=new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"),
              NameAr = "مدير التوظيف",
              NameEn = "Hiring Manager",
              PendingOnCode = "HiringManager"
            }, new RequestPendingOn
            {
              Id=new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"),
              NameAr = "المدير العام للقطاع",
              NameEn = "GM of Business Unit",
              PendingOnCode = "GMOfHiringManager"
            }, new RequestPendingOn
            {
              Id=new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"),
              NameAr = "نائب المحافظ عن القطاع",
              NameEn = "Deputy Governor of Business Unit",
              PendingOnCode = "DeputyGovernorOfHiringManager"
            }, new RequestPendingOn
            {
              Id=new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
              NameAr = "المسح الأمني",
              NameEn = "Security Unit",
              PendingOnCode = "SecurityUnit"
            }, new RequestPendingOn
            {
              Id=new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"),
              NameAr = "فريق المكافآت الشاملة",
              NameEn = "Compensation Team",
              PendingOnCode = "EMSCompensation"
            }, new RequestPendingOn
            {
              Id=new Guid("66466cef-764b-4e52-916a-818fae15fe4b"),
              NameAr = "مدير المكافآت الشاملة",
              NameEn = "Compensation Manager",
              PendingOnCode = "EMSCompensationTeamManager"
            }, new RequestPendingOn
            {
              Id=new Guid("5d2f1da1-3d6f-48f7-97f9-857bab155226"),
              NameAr = "الاكاديمية",
              NameEn = "Academy",
              PendingOnCode = "AcademyPool"
            },
            new RequestPendingOn
            {
            Id = new Guid("d8fd3cb5-9da7-42df-a4bf-7c1c9d238a5c"),
            NameAr = "شريك الاعمال",
            NameEn = "HRBP",
            PendingOnCode = "HRBP"
            },
            new RequestPendingOn
            {
            Id = new Guid("6e9948cd-a6d5-49cf-b46c-fc1f461d26d3"),
            NameAr = "وكيل المحافظ الإدارة الحالية",
            NameEn = "Deputy Governor of Current Sector",
            PendingOnCode = "DeputyGovernorOfCurrentSector"
            },
            new RequestPendingOn
            {
            Id = new Guid("1a47cf7b-34e1-493a-b5d9-925e9db24553"),
            NameAr = "وكيل النائب للقطاع الجديد",
            NameEn = "Deputy Governor of New Sector",
            PendingOnCode = "DeputyGovernorOfNewSector"
            },
            new RequestPendingOn
            {
            Id = new Guid("ba5c9ec5-d805-4b15-8426-04201cf61aa6"),
            NameAr = "مدير عام الإدارة الجديدة",
            NameEn = "GM of New Sector",
            PendingOnCode = "GMOfNewSector"
            },
            new RequestPendingOn
            {
            Id = new Guid("3de029f4-458f-4dff-888b-73e9213e2519"),
            NameAr = "شريك الاعمال",
            NameEn = "HPBR Pool",
            PendingOnCode = "HPBR"
            },
            new RequestPendingOn
            {
            Id = new Guid("46f12e94-6468-493c-82f3-d1e16d245137"),
            NameAr = "تخطيط القوى العاملة",
            NameEn = "OD Pool",
            PendingOnCode = "OD"
            },
            new RequestPendingOn
            {
            Id = new Guid("857ae4ee-a585-44d5-96ca-7ef4e6da5295"),
            NameAr = "برامج التوظيف الخاصة",
            NameEn = "On Boarding Pool",
            PendingOnCode = "OnBoarding"
            },
            new RequestPendingOn
            {
            Id = new Guid("246efa41-c477-4928-9a58-61bdd110ffc5"),
            NameAr = "وكيل رأس المال البشرى",
            NameEn = "HCDG",
            PendingOnCode = "HCDG"
            },
            new RequestPendingOn
            {
            Id = new Guid("a8c4f8b4-123d-483d-a17c-95abfd781f26"),
            NameAr = "مستوى البيئة الحية",
            NameEn = "Production (Level2)",
            PendingOnCode = "ProdLevel2"
            },
            new RequestPendingOn
            {
            Id = new Guid("ceac809b-ca14-4087-82c5-0275744fa847"),
            NameAr = "مستوى البيئة التجريبية",
            NameEn = "Non Production (Level2)",
            PendingOnCode = "NonProdLevel2"
            },
            new RequestPendingOn
            {
            Id = new Guid("c5f69b47-caa0-43b6-9346-3eef12f532a8"),
            NameAr = "مهندس ميداني",
            NameEn = "Field Engineer",
            PendingOnCode = "FieldEngineer"
            },
            new RequestPendingOn
            {
            Id = new Guid("a09e1f94-df0a-43db-93ed-afe1f788ae05"),
            NameAr = "عملية تكنولوجيا المعلومات",
            NameEn = "IT Operation",
            PendingOnCode = "ITOperation"
            },
            new RequestPendingOn
            {
            Id = new Guid("0f889988-badf-4822-8957-c94496b902c8"),
            NameAr = "فريق التأمين الطبي",
            NameEn = "Medical Insurance Team",
            PendingOnCode = "MedicalInsurance"
            },
            new RequestPendingOn
            {
            Id = new Guid("0f367bcd-7568-4efb-9c3e-65589a6c8c98"),
            NameAr = "قسم القيمة",
            NameEn = "Valuation Department",
            PendingOnCode = "ValuationTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("566cbb2e-f0a7-48ee-aafa-88f5357df597"),
            NameAr = "مدير قسم القيمة",
            NameEn = "Valuation Department Manager",
            PendingOnCode = "ValuationTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("c2541d69-6e80-415c-8c8b-d7b8fbce4e13"),
            NameAr = "قسم الإعفاءات و التأمين",
            NameEn = "Exemptions Department",
            PendingOnCode = "ExemptionsTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("def98904-4d1a-4b5f-923f-3d3137ac9a04"),
            NameAr = "مدير قسم الإعفاءات و التأمين",
            NameEn = "Exemptions Department Manager",
            PendingOnCode = "ExemptionsTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("7c564351-92a2-4daf-b838-0777c0a5be3d"),
            NameAr = "قسم التعريفة و القيود",
            NameEn = "Tariffs And Restrictions Department",
            PendingOnCode = "TariffsAndRestrictionsTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("935f0bfc-f5a2-4178-b474-6a0a31c3747f"),
            NameAr = "مدير قسم التعريفة و القيود",
            NameEn = "Tariffs And Restrictions Department Manager",
            PendingOnCode = "TariffsAndRestrictionsTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("a7510f14-2dec-40ba-a766-2f90644cd5fa"),
            NameAr = "قسم التعهدات",
            NameEn = "Pledges Department",
            PendingOnCode = "PledgesTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("0a58ab52-2953-4aaa-ac72-b88c27c6d986"),
            NameAr = "مدير قسم التعهدات",
            NameEn = "Pledges Department Manager",
            PendingOnCode = "PledgesTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("ad69b206-4589-4582-832f-46cf16a2594c"),
            NameAr = "قسم الغش التجاري",
            NameEn = "Commercial Fraud Department",
            PendingOnCode = "CommercialFraudTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("7d9b0cae-cf43-47e4-8bf9-4c575e2fa0a6"),
            NameAr = "مدير قسم الغش التجاري",
            NameEn = "Commercial Fraud Department Manager",
            PendingOnCode = "CommercialFraudTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("7c1fbf12-5040-4776-b613-0e9e7cf7701c"),
            NameAr = "قسم عمليات المشغلين",
            NameEn = "Operators Department",
            PendingOnCode = "OperatorsTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("9568fe59-9bb9-4911-bba2-1b6a39794995"),
            NameAr = "مدير قسم عمليات المشغلين",
            NameEn = "Operators Department Manager",
            PendingOnCode = "OperatorsTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("f6ac0d45-9fec-4eba-aaf8-d4423bc6396e"),
            NameAr = "قسم عمليات المعاينة/البري",
            NameEn = "Inspection Department",
            PendingOnCode = "InspectionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("14fdbf58-2be2-471f-99d9-6f20068669fb"),
            NameAr = "مدير قسم عمليات المعاينة/البري",
            NameEn = "Inspection Department Manager",
            PendingOnCode = "InspectionTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("017d1256-b199-405c-89a9-6af5e9031473"),
            NameAr = "قسم عمليات المعاينة/البحري",
            NameEn = "SeePorts Inspection Department",
            PendingOnCode = "SeePortsInspectionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("00118d26-9e10-4736-ad1d-e3f0e8e5ddf2"),
            NameAr = "مدير قسم عمليات المعاينة/البحري",
            NameEn = "SeePorts Inspection Department Manager",
            PendingOnCode = "SeePortsInspectionTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("6e8033b2-94cf-4583-ab95-c1eaa06b5984"),
            NameAr = "قسم عمليات المعاينة/الجوي",
            NameEn = "Airports Inspection Department",
            PendingOnCode = "AirportsInspectionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("f695def7-2256-4612-b9fe-a32eee00cec2"),
            NameAr = "مدير قسم عمليات المعاينة/الجوي",
            NameEn = "Airports Inspection Department Manager",
            PendingOnCode = "AirportsInspectionTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("fcee5073-9544-4f58-8708-e7b43d7fb319"),
            NameAr = "قسم عمليات المعاينة بعد الفسح",
            NameEn = "Inspection Customs Clearance Department",
            PendingOnCode = "InspectionCustomsClearanceTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("f2de0612-d576-48be-8e48-5cbe4b77ad18"),
            NameAr = "مدير قسم عمليات المعاينة بعد الفسح",
            NameEn = "Inspection Customs Clearance Department Manager",
            PendingOnCode = "InspectionCustomsClearanceTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("0fb94c1c-d453-496f-bf33-1b8a6b5004fe"),
            NameAr = "قسم الاستقبال و الفسح",
            NameEn = "Declaration And Clearance Department",
            PendingOnCode = "DeclarationAndClearanceTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("a08939ff-fbdc-4176-8fd2-ac10e91e642a"),
            NameAr = "مدير قسم الاستقبال و الفسح",
            NameEn = "Declaration And Clearance Department Manager",
            PendingOnCode = "DeclarationAndClearanceTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("3496dd4f-92ab-4899-bedc-51cb23974bcc"),
            NameAr = "قسم المركبات",
            NameEn = "Vehicle Department",
            PendingOnCode = "VehicleTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("5063da8a-2119-4c87-b160-269c891cac74"),
            NameAr = "مدير قسم المركبات",
            NameEn = "Vehicle Department Manager",
            PendingOnCode = "VehicleTeamManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("b7ddbdad-edfb-4212-98fe-789e67ae1999"),
            NameAr = "قسم الإدخال المؤقت",
            NameEn = "Temporary Entry Department",
            PendingOnCode = "TemporaryEntryTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("4958eabf-c7f9-46fb-bef7-cb2fa234283c"),
            NameAr = "مدير قسم الإدخال المؤقت",
            NameEn = "Vehicle Department Manager",
            PendingOnCode = "TemporaryEntryTeamManager"
            },
            new RequestPendingOn
            {
                Id=new Guid("3660c609-ccbf-4059-8228-89479ab69c80"),
                NameAr = "فريق الأمن السيبرانى",
                NameEn = "Cyber Security",
                PendingOnCode = "CyberSecuritySAC"
            },
            new RequestPendingOn
            {
                Id=new Guid("0ead4052-6248-48fa-be81-dd3e6ec0ca78"),
                NameAr = "فريق إدارة الوصول",
                NameEn = "Access Management",
                PendingOnCode = "AccessManagementSAC"
            },
            new RequestPendingOn
            {
                Id=new Guid("dd770114-338d-4b19-9f6b-90f96ae24360"),
                NameAr = "فريق التنفيذ",
                NameEn = "Execution Team",
                PendingOnCode = "ExecutionTeamSAC"
            },
            new RequestPendingOn
            {
            Id = new Guid("052bd996-189f-409a-947e-6015c4f0cfbc"),
            NameAr = "مشرف / حارس امن المرافق - دخول",
            NameEn = "entry Location Executer",
            PendingOnCode = "entryLocationExecuter"
            },
            new RequestPendingOn
            {
            Id = new Guid("e07db067-0f3d-40b7-a96b-cdd4d93a2f0f"),
            NameAr = "مشرف / حارس امن المرافق - خروج",
            NameEn = "exit Location Executer",
            PendingOnCode = "exitLocationExecuter"
            },
            new RequestPendingOn
            {
            Id = new Guid("484fde6b-d0d3-4122-b830-6d9d888d9fad"),
            NameAr = "مشرف / حارس امن المرافق - دخول - خروج",
            NameEn = "entry Exit Pool",
            PendingOnCode = "entryExitPool"
            },
            new RequestPendingOn
            {
            Id = new Guid("ecc74439-0581-48bd-83b6-b86ac3bcf3a1"),
            NameAr = "مدير امن المرافق",
            NameEn = "Security Manager",
            PendingOnCode = "SecurityManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("0c511c4e-98b3-40cd-b474-2000d0a28bd0"),
            NameAr = "فريق الأمن",
            NameEn = "Security Pool",
            PendingOnCode = "SecurityPool"
            },
            new RequestPendingOn
            {
            Id = new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"),
            NameAr = "المدير العام لشركاء الأعمال لرأس المال البشري",
            NameEn = "Human Capital Business Partner GM",
            PendingOnCode = "HumanCapitalBusinessPartnerGM"
            },
            new RequestPendingOn
            {
            Id = new Guid("b8371447-6b5b-4ca5-bc0c-e793dffe4697"),
            NameAr = "مدير إدارة التوظيف و التأهيل",
            NameEn = "Hiring And Onboarding Director",
            PendingOnCode = "HiringAndOnboardingDirector"
            },
            new RequestPendingOn
            {
            Id = new Guid("0036850c-741f-42cf-bb96-56c64a0aade6"),
            NameAr = "مستشار",
            NameEn = "Consultant",
            PendingOnCode = "Consultant"
            },
            new RequestPendingOn
            {
            Id = new Guid("3216344c-90b1-4081-98d4-4249a95414c9"),
            NameAr = "إدارة التميز المؤسسي",
            NameEn = "Organizational Excellence",
            PendingOnCode = "OrganizationalExellance"
            },
            new RequestPendingOn
            {
            Id = new Guid("6a787c7b-b649-4ff5-9249-0ed24f6a3e48"),
            NameAr = "فريق التنفيذ",
            NameEn = "Execution Team",
            PendingOnCode = "ExecutionTeamPDR"
            },
            new RequestPendingOn
            {
            Id = new Guid("a7c96d36-9d2c-4065-b9d6-f8c96a078d4d"),
            NameAr = "إدارة التميز المؤسسي",
            NameEn = "Organizational Excellence",
            PendingOnCode = "OrganizationalExellancePolicy"
            },
            new RequestPendingOn
            {
            Id = new Guid("7c69da03-a47c-4553-922d-445350427e67"),
            NameAr = "إدارة التميز المؤسسي",
            NameEn = "Organizational Excellence",
            PendingOnCode = "OrganizationalExellanceSLA"
            },
            new RequestPendingOn
            {
            Id = new Guid("d2c15cfc-8ef1-4d1b-bea6-bfc18007e95c"),
            NameAr = "إدارة التميز المؤسسي",
            NameEn = "Organizational Excellence",
            PendingOnCode = "OrganizationalExellanceCertificate"
            },
            new RequestPendingOn
            {
            Id = new Guid("8fcb8b77-d80d-443c-92b2-67779827387c"),
            NameAr = "فريق التنفيذ",
            NameEn = "Execution Team",
            PendingOnCode = "ExecutionTeamPolicy"
            },
            new RequestPendingOn
            {
            Id = new Guid("f14a28e1-9c45-43b8-a34e-4cc1b49c549a"),
            NameAr = "فريق التنفيذ",
            NameEn = "Execution Team",
            PendingOnCode = "ExecutionTeamSLA"
            },
            new RequestPendingOn
            {
            Id = new Guid("da8a8e5b-66eb-4d18-8a91-07617adc8a64"),
            NameAr = "فريق التنفيذ",
            NameEn = "Execution Team",
            PendingOnCode = "ExecutionTeamCertificate"
            },
             new RequestPendingOn
            {
            Id = new Guid("cfbc592b-0074-4753-9b0b-1df2ffd55b9e"),
            NameAr = "المدير الثاني (الحالي)",
            NameEn = "Second Manager (Current)",
            PendingOnCode = "SeconedManager"
            },
                      new RequestPendingOn
            {
            Id = new Guid("11c02ba8-8762-453c-bf22-348f26dc30d2"),
            NameAr = "المدير المستقبلي",
            NameEn = "Future Manager",
            PendingOnCode = "FutureManager"
            },
                                           new RequestPendingOn
            {
            Id = new Guid("bcc7ddc7-107f-4a87-ab56-876c46c2551e"),
            NameAr = "المدير الثاني المستقبلي",
            NameEn = "Second Manager (Future)",
            PendingOnCode = "ManagerOfFutureManager"
            },

            new RequestPendingOn
            {
            Id = new Guid("515b7ea6-6ced-458f-8dde-259922311c26"),
            NameAr = "إدارة الهوية والوصول",
            NameEn = "Access Management Team",
            PendingOnCode = "AccessManagementIAM"
            },
            new RequestPendingOn
            {
            Id = new Guid("129ebfa2-0ec0-4302-9c4c-77c381b27dca"),
            NameAr = "إدارة الحوكمة والامتثال",
            NameEn = "Governance and Compliance Management",
            PendingOnCode = "GovernanceComplianceIAM"
            },
            new RequestPendingOn
            {
            Id = new Guid("f5e0eabf-145b-4818-9004-9a1c3591bfe9"),
            NameAr = "المدير المباشر",
            NameEn = "Direct Manager",
            PendingOnCode = "DirectManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("6c592b9a-1d9b-4840-952f-5f7810144c55"),
            NameAr = "المدير العام لشريك الأعمال لرأس المال البشري",
            NameEn = "HR Business Partner General Manager",
            PendingOnCode = "HRBusinessPartnerGM"
            },
            new RequestPendingOn
            {
            Id = new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"),
            NameAr = "شريك الأعمال",
            NameEn = "HR Business Partner",
            PendingOnCode = "AssignedHRBusinessPartner"
            },
            new RequestPendingOn
            {
            Id = new Guid("cb914a30-da1a-44b7-b08e-2a62a38b6d17"),
            NameAr = "مدير المدير المباشر",
            NameEn = "Manager Of Direct Manager",
            PendingOnCode = "ManagerOfDirectManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("cbfc0905-99d3-4c3a-931d-d42f6907d6a6"),
            NameAr = "فريق تنفيذ استثناء امنى",
            NameEn = "Secuirty Exception Execution Team",
            PendingOnCode = "ExecutionTeam_Sec_Exception"
            },
            new RequestPendingOn
            {
            Id = new Guid("42207da6-74d3-4e51-bd48-91d01dc4464a"),
            NameAr = "فريق التنفيذ عن بعد لعمليات الأمن",
            NameEn = "Security Operation Remote Execution Team",
            PendingOnCode = "ExecutionTeam_Sec_Operation_Remote"
            },
            new RequestPendingOn
            {
            Id = new Guid("dab80072-51ad-4ee4-adff-1848ecc1e22b"),
            NameAr = "فريق تنفيذ نقطة النهاية الأمنية",
            NameEn = "Security Endpoint Execution Team",
            PendingOnCode = "ExecutionTeam_Sec_Endpoint"
            },
            new RequestPendingOn
            {
            Id = new Guid("c726169c-3796-4e7c-bba4-98384a13e4eb"),
            NameAr = "فريق تنفيذ امتياز العمليات الأمنية",
            NameEn = "Security Operation Privilege Execution Team",
            PendingOnCode = "ExecutionTeam_Sec_Operation_Privilege"
            },
            new RequestPendingOn
            {
              Id=new Guid("d840b154-6692-411a-b862-9df3b23e928a"),
              NameAr = "استفسار فريق التنفيذ في البوابة",
              NameEn = "INQUIRY PORTAL EXECITION TEAM",
              PendingOnCode = "INQUIRYPORTALExecutionTeam"
            },
              ///new pendingOn codes for tranfer process request
            new RequestPendingOn
            {
            Id = new Guid("68d4fc1a-8c61-4b60-b4e4-765dbb534317"),
            NameAr = " المدير المباشر الحالي",
            NameEn = "Current Line Manager",
            PendingOnCode = "EMSCurrentManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"),
            NameAr = "المدير الثاني (الحالي)",
            NameEn = "Second Manager (Current)",
            PendingOnCode = "EMSSecondManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("de838741-44d9-44bd-aa39-80e6c2e681cb"),
            NameAr = "فريق التطوير التنظيمي وتخطيط القوى العاملة",
            NameEn = "OD Team",
            PendingOnCode = "EMSODTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("ce2f82e8-1f1f-4c07-9174-6ba95f620057"),
            NameAr = "مدير إدارة التطوير التنظيمي وتخطيط القوى العاملة",
            NameEn = "OD Director",
            PendingOnCode = "EMSODDirector"
            },
             new RequestPendingOn
            {
            Id = new Guid("d7aebd7d-c0b7-4ed0-b123-e52f624306b0"),
            NameAr = "مدير إدارة شركاء أعمال الموارد البشرية",
            NameEn = "HRBP Director",
            PendingOnCode = "EMSHRBusinessPartnerDirector"
            },
            new RequestPendingOn
            {
            Id = new Guid("44c46ad7-3279-4e2f-8199-d14ffd9c0439"),
           NameAr = " المدير المباشر المستقبلي",
            NameEn = "Future Line Manager",
            PendingOnCode = "EMSFutureManagerGMBU"
            },
            new RequestPendingOn
            {
            Id = new Guid("e0c9da67-993f-4fe6-b8f7-29b6277b16b6"),
            NameAr = "مدير إدارة التعويضات",
            NameEn = "Compensation director",
            PendingOnCode = "EMSCompensationDirector"
            },
            new RequestPendingOn
            {
            Id = new Guid("03248026-8edd-4794-ab07-b9929be63c0a"),
            NameAr = "نائب/ وكيل المحافظ للقطاع الحالي",
            NameEn = "Vice/Deputy Governor of Current Sector",
            PendingOnCode = "EMSDeputyGovernerCurrentSector"
            },
            new RequestPendingOn
            {
            Id = new Guid("02bc4e52-6448-4a03-9e11-4a201d604750"),
            NameAr = "نائب/ وكيل المحافظ للقطاع المنتقل إليه",
            NameEn = "Vice/Deputy Governor of Future Sector",
            PendingOnCode = "EMSDeputyGovernerFutureSector"
            },
             new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6676"),
            NameAr = "المحافظ",
            NameEn = "Governor",
            PendingOnCode = "EMSGoverner"
            },
            new RequestPendingOn
            {
            Id = new Guid("a9891ed7-490f-470c-a172-d93ce87003ff"),
            NameAr = "وكيل المحافظ لرأس المال البشري",
            NameEn = "Human Capital Deputy Governor",
            PendingOnCode = "HumanCapitalDeputyGovernor"
            },
            new RequestPendingOn
            {
            Id = new Guid("021f0267-f223-443a-991d-9acf395f9e6d"),
            NameAr = "مدير عام عمليات رأس المال البشري",
            NameEn = "Human Capital Operational General Manager",
            PendingOnCode = "HCOperationalGeneralManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("c268898b-17a9-4265-9ae8-ee1ffa205a24"),
            NameAr = "فريق البنية التحتية",
            NameEn = "Infrastructure Team",
            PendingOnCode = "InfrastructureTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("1a1009e1-9ef1-4582-846e-a92a74d62c5d"),
            NameAr = " أخصائي دعم الفني لتقنية المعلومات أول",
            NameEn = "IT Support Senior Specialist",
            PendingOnCode = "ITSupportSeniorSpecialist"
            },
            new RequestPendingOn
            {
            Id = new Guid("c551bb2a-d795-482c-a139-ac3652abd43c"),
            NameAr = "نظام Flexera",
            NameEn = "Flexera System",
            PendingOnCode = "FlexeraSystem"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6677"),
            NameAr = "المدير العام لشركاء الأعمال",
            NameEn = "HRBP GM",
            PendingOnCode = "HRBPGM"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6678"),
            NameAr = "وكيل المحافظ للقطاع الحالي",
            NameEn = "Deputy Governor of Current Sector",
            PendingOnCode = "CurrentDeputyViceGov"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6679"),
            NameAr = "وكيل المحافظ للقطاع الجديد",
            NameEn = "Deputy Governor of New Sector",
            PendingOnCode = "FutureDeputyViceGov"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6688"),
            NameAr = "وكيل المحافظ لرأس المال البشري",
            NameEn = "Deputy Governor of HC",
            PendingOnCode = "DeputyGovHC"
            },
            new RequestPendingOn
            {
            Id = new Guid("4b3a8f2a-7b73-47e6-830a-f135ce30f668"),
            NameAr = "المدير العام لشركاء الأعمال",
            NameEn = "HRBP GM",
            PendingOnCode = "EMSHRBusinessPartnerGM"
            },
            new RequestPendingOn
            {
            Id = new Guid("1ae9ae22-177c-403a-97a1-105f3e0837de"),
            NameAr = "فريق التنفيذ بديوان",
            NameEn = "Diwan Execution Team",
            PendingOnCode = "DIWANExecutionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("fb4612b1-db34-4128-97df-db5ad636622e"),
            NameAr = "فريق التنفيذ في SAP ERP",
            NameEn = "SAP ERP Execution Team",
            PendingOnCode = "SAPERPExecutionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("27ac5b08-cce2-4967-aa10-ca1d6ed319fb"),
            NameAr = "فريق التنفيذ بسهل",
            NameEn = "SAHL Execution Team",
            PendingOnCode = "SAHLExecutionTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("24592973-a36b-4983-9c60-70037924507a"),
            NameAr = "فريق التنفيذ إيراد",
            NameEn = "ERAD ExecutionTeam",
            PendingOnCode = "ExecutionTeamERADAccess"
            },
            new RequestPendingOn
            {
            Id = new Guid("272c4ef6-04eb-4dd1-bc92-0f04e38944af"),
            NameAr = "فريق عناية الموظفين",
            NameEn = "Employee services team",
            PendingOnCode = "EmployeeServicesTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("02ddc0ed-5cb9-4fbc-a482-4687bfd79bdf"),
            NameAr = "فريق دعم ساب",
            NameEn = "SAP Admin Support",
            PendingOnCode = "SAPAdminSupport"
            },
            new RequestPendingOn
            {
            Id = new Guid("56b86b02-cab6-412b-8579-88ac003eaab5"),
            NameAr = "ضريبة القيمة المضافة - الحالة والامتثال",
            NameEn = "VAT - Case And Compliance",
            PendingOnCode = "VATCaseAndCompliance"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-b4c9512103d1"),
            NameAr = "الزكاة - الدعوى والامتثال",
            NameEn = "Zakah - Case And Compliance",
            PendingOnCode = "ZakahCaseAndCompliance"
            },
            new RequestPendingOn
            {
            Id = new Guid("7cdf682e-a231-4671-a4ed-0756cf60960b"),
            NameAr = "الموارد البشرية",
            NameEn = "HR Officer",
            PendingOnCode = "HROfficers"
            },
            new RequestPendingOn
            {
            Id = new Guid("462de367-7d74-476e-be39-eefe282f4879"),
            NameAr = "إدارة الاتصالات الإدارية",
            NameEn = "Documentation & Administration Department",
            PendingOnCode = "DocumentationDepartment"
            },
            new RequestPendingOn
            {
            Id = new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"),
            NameAr = "مدير عام الإدارة الحالية",
            NameEn = "GM of Current Business Unit",
            PendingOnCode = "EMSSecondManagerN2"
            },
            new RequestPendingOn
            {
            Id = new Guid("20fb31c9-8f90-4906-903c-54d4a5e9e516"),
            NameAr = "المدير الثاني (الحالي)",
            NameEn = "Second Manager (Current)",
            PendingOnCode = "EMSSecondManagerN3"
            },
            new RequestPendingOn
            {
            Id = new Guid("7ca77705-1a78-4cc5-b642-b2a64134262b"),
            NameAr = "مدير عام الإدارة المنتقل إليها",
            NameEn = "GM of Future Department" ,
            PendingOnCode = "EMSFutureManagerGMBUN1"
            },
            new RequestPendingOn
            {
            Id = new Guid("1284dedf-a353-4bd0-b339-8a85dd7c8e43"),
            NameAr = "المدير الثاني (المستقبلي)",
            NameEn = "Second Manager (Future)",
            PendingOnCode = "EMSFutureManagerGMBUN2"
            },
            new RequestPendingOn
            {
            Id = new Guid("f675e760-cf8f-4404-ae52-aa181032a79e"),
            NameAr = "المدير المباشر المستقبلي",
            NameEn = "Future Line Manager",
            PendingOnCode = "EMSFutureManagerGMBUN3"
            },
            new RequestPendingOn
            {
            Id = new Guid("cb24a4f9-ee8f-4dbe-9bf4-f739ee10cdaa"),
            NameAr = "فريق التنفيذ إيراد",
            NameEn = "ERAD Execution Team",
            PendingOnCode = "ExecutionTeamERADIssueReporting"
            }, new RequestPendingOn
            {
            Id = new Guid("cb24a4f9-ee8f-4dbe-9bf4-f749ee10cdaa"),
            NameAr = "نائب المحافظ لخدمات اوتار",
            NameEn = "DPT",
            PendingOnCode = "AwtarDPT"
            }, new RequestPendingOn
            {
            Id = new Guid("cb24a4f9-ee8f-4dbe-9bf4-f759ee10cdaa"),
            NameAr = "المحافظ",
            NameEn = "Governor",
            PendingOnCode = "AwtarGovernor"
            },
            new RequestPendingOn
            {
            Id = new Guid("cd859ad8-ff7a-4b6a-94ff-a347a46dd875"),
            NameAr = "مدير فريق البنية التحتية",
            NameEn = "Infrastructure Team Director",
            PendingOnCode = "InfrastructureTeamDirector"
            }, new RequestPendingOn
            {
            Id = new Guid("feebf526-a0c9-47e8-bd10-44bdd58e77d7"),
            NameAr = "مدير عام فريق البنية التحتية",
            NameEn = "Infrastructure Team GM",
            PendingOnCode = "InfrastructureTeamGM"
            },
            new RequestPendingOn
            {
            Id = new Guid("fa165cb2-cbd8-4864-984f-e90888209687"),
            NameAr = "الموظف المختار",
            NameEn = "Selected Employee",
            PendingOnCode = "SelectedEmployee"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-a5c9512103d1"),
            NameAr = "نائب/ وكيل المحافظ للقطاع",
            NameEn = "Deputy Governor of Business Unit",
            PendingOnCode = "EMSDeputyViceGovernorBusiness"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-a5c9512104d1"),
            NameAr = "نائب/ وكيل المحافظ للقطاع",
            NameEn = "Deputy Governor of Business Unit",
            PendingOnCode = "EMSDeputyViceGovernerBusiness"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-c6c9512103d1"),
            NameAr = "فريق التدوير الوظيفي",
            NameEn = "Mobility Specialist",
            PendingOnCode = "EMSMobilityTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-b6c9512103d1"),
            NameAr = "مدير إدارة التدوير الوظيفي",
            NameEn = "Mobility Director",
            PendingOnCode = "EMSMobilityDirector"
            },
            new RequestPendingOn
            {
            Id = new Guid("ea094b94-d446-41fd-84ba-f6c9512103d1"),
            NameAr = "المحافظ",
            NameEn = "Governor",
            PendingOnCode = "EMSGOVERNOR"
            },
            new RequestPendingOn
            {
            Id = new Guid("dab1f172-128c-4331-8974-5c8b68addf41"),
            NameAr = "إدارة أصول البنية التحتية",
            NameEn = "Infrastructure Asset Management",
            PendingOnCode = "InfrastructureAssetManagement"
            },
            new RequestPendingOn
            {
            Id = new Guid("a8d7cea4-ad53-41c5-9173-9d24d2da31b9"),
            NameAr = "عمليات التقنية – تسليم الأصول",
            NameEn = "IT Operation – Asset Delivery",
            PendingOnCode = "ITAssetDelivery"
            },
            new RequestPendingOn
            {
            Id = new Guid("ca4065c5-3579-4337-8571-bb4a01d33bf1"),
            NameAr = "المدير المباشر الجديد",
            NameEn = "New Direct Manager",
            PendingOnCode = "NewDM"
            },
            new RequestPendingOn
            {
            Id = new Guid("7673621b-fee1-45dd-9453-94e28b0907df"),
            NameAr = "مالك الإجراء",
            NameEn = "Business Owner",
            PendingOnCode = "IRBusinessOwner"
            },
            new RequestPendingOn
            {
            Id = new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
            NameAr = "فريق الطلب",
            NameEn = "Demand Team",
            PendingOnCode = "IRDemandTeam"
            },
            new RequestPendingOn
            {
            Id = new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
            NameAr = "مدير عام",
            NameEn = "General Manager",
            PendingOnCode = "IRGeneralManager"
            },
            new RequestPendingOn
            {
            Id = new Guid("8aeccab2-e59b-4eb2-b4b3-6b885a764a0e"),
            NameAr = "نائب المحافظ لتقنية المعلومات والرقمنة",
            NameEn = "IT & Digitlizing Vice Governor",
            PendingOnCode = "IRITVG"
            },
            new RequestPendingOn
            {
            Id = new Guid("40281bdc-4ff4-4335-969a-80386ee471f2"),
            NameAr = "مدير أنشطة الاتصالات الداخلية",
            NameEn = "Internal Communications Activities Director",
            PendingOnCode = "CCDirector"
            }
            , new RequestPendingOn
            {
              Id=new Guid("D1FB0C7E-E7D7-4E1E-885C-171149B1B1DC"),
              NameAr = "المدير العام للمواهب والأداء",
              NameEn = "GM of Talent and Performance",
              PendingOnCode = "EMSGMTalentManagementAndPerformance"
            }, new RequestPendingOn
            {
              Id=new Guid("6153118E-33F3-456A-8BDD-210D506C754D"),
              NameAr = "نائب المحافظ",
              NameEn = "Deputy Governor HR",
              PendingOnCode = "EMSDeputyGovernorHR"
            }, new RequestPendingOn
            {
              Id=new Guid("ff8546b0-f11a-4977-ab6f-cc77762fc09f"),
              NameAr = "أخصائي دعم التدريب",
              NameEn = "Training Support Specialist",
              PendingOnCode = "TrainingSupport"
            }, new RequestPendingOn
            {
              Id=new Guid("a1847c12-258e-40ec-85c6-4377fbffeef1"),
              NameAr = " مدير عام تحليل المخاطر",
              NameEn = "General Manager - Risk Analytics",
              PendingOnCode = "GMRiskAnalytics"
            }, new RequestPendingOn
            {
              Id=new Guid("886ef11c-1675-41ba-83c7-cbe21dbf0cd4"),
              NameAr = "فريق تنفيذ تحليلات المخاطر",
              NameEn = "Execution Pool – Risk Analytics",
              PendingOnCode = "ExecutionPoolRiskAnalytics"
            }, new RequestPendingOn
            {
              Id=new Guid("e9d0d235-0e15-4881-8c9b-c47418949a43"),
              NameAr = "فريق تحليلات المخاطر",
              NameEn = "Risk Analytics - Pool",
              PendingOnCode= "RiskAnalyticsPool"
            }, new RequestPendingOn
            {
              Id=new Guid("24fe2d72-05df-40a5-a628-2295148979ab"),
              NameAr = "مالك تطبيق تكنولوجيا المعلومات",
              NameEn = "IT Application Owner",
              PendingOnCode = "ITApplicationOwnerSAS"
            }, new RequestPendingOn
            {
              Id=new Guid("52f825a9-3619-4a2f-a056-f59be056ae8a"),
              NameAr = "الأمن السيبراني",
              NameEn = "Cyber Security",
              PendingOnCode = "CyberSecuritySAS"
            }, new RequestPendingOn
            {
              Id=new Guid("2a1d6144-e2f3-47b1-b3a5-452550e14087"),
              NameAr = "فريق التنفيذ",
              NameEn = "Execution Team",
              PendingOnCode = "SASExecutionTeam"
            }, new RequestPendingOn
            {
              Id=new Guid("ed3c0b0e-0baa-49aa-8653-6b9674a83bd5"),
              NameAr = "إدارة الوصول",
              NameEn = "Access Management",
              PendingOnCode = "AccessManagementSAS"
            }, new RequestPendingOn
            {
              Id=new Guid("745aaca4-97b5-4231-8815-3eb3f3365213"),
              NameAr = "فريق تنفيذ معلومات البيان الجمركي",
              NameEn = "DID Execution Team",
              PendingOnCode = "DIDExecutionTeam"
            }, new RequestPendingOn
            {
              Id=new Guid("1e7fa7e0-ac84-42c6-a03a-0866ba2681b5"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "GREETERITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("782d77c8-e23d-4981-bd20-1c8968541af9"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "DIWANITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("b6a5db00-40be-4b50-b2b9-674f707e3ecf"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SAPERPITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("5bcd10bc-00ae-4a55-a10d-4b41528515d7"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "OPENTEXTITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("48675ee6-5448-4dd6-9385-0c3518fbcdb0"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "CHATBOTITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("9f26838d-c8e5-4334-aa8e-92df5af35a68"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "FATCAITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("ab073ad7-e873-41cd-97a2-697a1a23d1bf"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "INQUIRYPORTALITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("b2b3fb28-4140-48cf-aac1-313d9804a0cc"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "MLSDITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("604df127-d6e4-4620-95b6-8992b27acb72"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SAMAINQUIRYITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("0c4b83d7-861b-4a1b-b514-e5e1a2195742"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "RETTITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("910112e7-bfbb-48ba-9e36-ff04b1bf5843"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "LIVECHATITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("478db17d-f69c-4ca4-a005-927fac610697"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SASSMARTCONTRACTITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("1e0cff1a-b9c8-476b-bb5a-1475b3fdcfe7"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SAHLITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("a98375c4-0dca-47b4-8ab0-237bd19e2cbf"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "DPPITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("84251017-4e44-4534-9308-d44351747b5c"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SMSITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("4ffe1f80-f6c4-49dd-ae03-71dd98b0a358"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "BPMITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("48418bdd-3491-4010-a85c-de3dfba89aae"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "GSTCITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("a54b03ca-ed94-40ea-a846-3550729b2f08"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "NEBRASITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("41fa2347-22c1-408b-b0fc-ae80e56f1d9d"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "ERADITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("d3014070-2e48-4b78-a244-8dffd8b25648"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "EINVOICEITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("b1190d51-9171-4416-a948-671ccb3e6990"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "MURASALATITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("b7bef024-d307-40d9-a41a-da5776b279f9"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "ZAKATYITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("3e6a05e2-bddc-4f10-a23b-ed7206021810"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "DIDITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("c18f713e-7ce1-416b-a15f-da6653a87e08"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "REMEDYITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("d40ab1e4-e2f7-430b-8a72-a27f918ec550"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "CRMITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("bf42ed0c-8f41-4d64-b7b6-e9ee342a7949"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "JIRAITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("9a41c71f-79a4-4010-a985-a7786f70b499"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "LIJANITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("a1372955-f836-4946-a784-542ddde8b9ed"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "MOJITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("92e50825-0177-4314-b791-c5a5a26d1eda"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "PEGAITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("3e338049-4c48-4b42-b810-670693253273"),
              NameAr = "المالك التقني للتطبيق",
              NameEn = "IT Application Owner",
              PendingOnCode = "SAMASERVICESITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("f5bde26d-5c8b-444d-afa0-48b570b293e0"),
              NameAr = "مالك تطبيق تكنولوجيا المعلومات",
              NameEn = "IT Application Owner",
              PendingOnCode = "MICROSOFTTEAMSITApplicationOwner"
            }, new RequestPendingOn
            {
              Id=new Guid("c75d9e15-2092-49d0-a3c0-5b69648a6226"),
              NameAr = "مالك تطبيق تكنولوجيا المعلومات",
              NameEn = "IT Application Owner",
              PendingOnCode = "WEBEXITApplicationOwner"
            }, new RequestPendingOn
            {
                Id=new Guid("f130ce50-9d3c-4478-a737-0084d88f22d9"),
                NameAr = "مجموعة الشبكات",
                NameEn = "Networks Pool",
                PendingOnCode = "NetworksPool"
            }, new RequestPendingOn
            {
                Id=new Guid("89ac8eca-28fb-468c-a7a1-6fb84ffc3578"),
                NameAr = "مجموعة عمليات الأنظمة وقواعد البيانات",
                NameEn = "Systems And Database Operations Pool",
                PendingOnCode = "SystemsAndDatabaseOpsPool"
            }, new RequestPendingOn
            {
                Id=new Guid("9b433dfd-2a78-4dec-bd63-4e9ee939b50b"),
                NameAr = "نائب المحافظ للعمليات",
                NameEn = "Deputy Of Operations",
                PendingOnCode = "DeputyOfOperations"
            }, new RequestPendingOn
            {
                Id=new Guid("013a25ae-12b7-49b5-a5b4-fdb3fa36cb93"),
                NameAr = "وكيل المحافظ للتحليل والمخاطر",
                NameEn = "Deputy Of Analysis And Risk",
                PendingOnCode = "DeputyOfAnalysisAndRisk"
            }, new RequestPendingOn
            {
                Id=new Guid("93a4e848-f495-4050-8dca-6585cffa6d73"),
                NameAr = "وكيل المحافظ التواصل المؤسسي والتوعية",
                NameEn = "Deputy Of Corporate Communications And Awareness",
                PendingOnCode = "DeputyOfCorporateCommunicationsAndAwareness"
            }, new RequestPendingOn
            {
                Id=new Guid("865b1a8b-4229-451f-8beb-887462fdf8d8"),
                NameAr = "وكيل المحافظ للشؤون المالية والإدارية",
                NameEn = "Deputy Of Financial And Administrative Affairs",
                PendingOnCode = "DeputyOfFinancialAndAdministrativeAffairs"
            }, new RequestPendingOn
            {
                Id=new Guid("2ca92119-bddf-4766-9f56-4dfeb2f25024"),
                NameAr = "نائب المحافظ للأنظمة التقنية والرقمنة",
                NameEn = "Deputy Of Technical Systems And Digitization",
                PendingOnCode = "DeputyOfTechnicalSystemsAndDigitization"
            }, new RequestPendingOn
            {
                Id=new Guid("6d07e4bd-0269-453b-b32a-4942ffa693d9"),
                NameAr = "وكيل المحافظ لرأس المال البشري",
                NameEn = "Deputy Of Human Capital",
                PendingOnCode = "DeputyOfHumanCapital"
            }, new RequestPendingOn
            {
                Id=new Guid("b0aeb196-ec85-49ee-9111-95eea132919d"),
                NameAr = "نائب المحافظ الشؤون القانونية والالتزام",
                NameEn = "Deputy Of Legal Affairs And Compliance",
                PendingOnCode = "DeputyOfLegalAffairsAndCompliance"
            }, new RequestPendingOn
            {
                Id=new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b4"),
                NameAr = "نائب المحافظ الاستراتيجية و التطوير",
                NameEn = "Deputy Of Strategy And Development",
                PendingOnCode = "DeputyOfStrategyAndDevelopment"
            }, new RequestPendingOn
            {
                Id=new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b5"),
                NameAr = "مراجعة الالتزام",
                NameEn = "Compliance Review",
                PendingOnCode = "GSTCAPPRequests"
            }, new RequestPendingOn
            {
                Id=new Guid("799aadc6-b227-45b6-bec7-1b6239604ec2"),
                NameAr = "منتجات و خدمات البيانات",
                NameEn = "Data Products And Services",
                PendingOnCode = "DataProductsAndServices"
            }, new RequestPendingOn
            {
                Id=new Guid("035226e8-7f3d-4aa2-a5e5-a699d1fa6a98"),
                NameAr = "ذكاء الأعمال",
                NameEn = "Business Intelligence",
                PendingOnCode = "BusinessIntelligence"
            }, new RequestPendingOn
            {
                Id=new Guid("6feb4c44-3e2c-4157-b6d4-c27055ded984"),
                NameAr = "مدير وحدة التسجيل لأهلية الاسترداد",
                NameEn = "Refund Eligibility Registration Unit Manager",
                PendingOnCode = "RegistrationUnitManager"
            }, new RequestPendingOn
            {
                Id=new Guid("13d5e617-a5c1-44aa-9755-e18de56a0d96"),
                NameAr = "مدير قسم خدمات التسجيل والوسطاء",
                NameEn = "Registration and Brokers Services Section Manager",
                PendingOnCode = "RegistrationSectionManager"
            }, new RequestPendingOn
            {
                Id=new Guid("4e466a54-cdff-4a11-9043-27f1a4b376dd"),
                NameAr = "مدير دعم الخدمات والعمليات",
                NameEn = "Services and Operations Support Director",
                PendingOnCode = "OperationsSupportDirector"
            }, new RequestPendingOn
            {
                Id=new Guid("b6e42e08-f5fd-4bd1-b2c1-ba22c2719ad3"),
                NameAr = "مدير عام العمليات المركزية",
                NameEn = "Central Operations General Manager",
                PendingOnCode = "OperationsGM"
            }, new RequestPendingOn
            {
                Id=new Guid("2aafa6e9-8d2b-4949-a325-4ca65ad27f74"),
                NameAr = "التحليلات المتقدمة",
                NameEn = "Advanced analytics",
                PendingOnCode = "AdvanceAnalytics"
            }, new RequestPendingOn
            {
                Id=new Guid("51c68a85-6bba-4b21-87c5-33c1cea3dfe9"),
                NameAr = "مالك البيانات",
                NameEn = "Data Owner",
                PendingOnCode = "AssigneeUserDataAnalytics"
            }, new RequestPendingOn
            {
                Id=new Guid("dd82f9dc-73ac-4bb4-89bb-0a6ff59bc6fb"),
                NameAr = "مكتب إدارة البيانات",
                NameEn = "Data Management Office",
                PendingOnCode = "DataManagementOffice"
            }, new RequestPendingOn
            {
                Id=new Guid("909bd810-b80d-420e-9303-4d0a4e672a77"),
                NameAr = "دعم إتخاذ القرار ورؤى البيانات",
                NameEn = "Decision support and data insights",
                PendingOnCode = "DecisionSupportAndDataInsights"
            }, new RequestPendingOn
            {
                Id=new Guid("f113e4dc-b21e-4828-996a-e521beb5f917"),
                NameAr = "التحليلات",
                NameEn = "Analytics",
                PendingOnCode = "Analytics"
            }, new RequestPendingOn
            {
                Id=new Guid("009c5e38-9a26-4513-bc5f-9e65c5ac84ae"),
              NameAr = "فريق تنفيذ المرسلات",
              NameEn = "MURASALAT Execution Team",
                PendingOnCode = "MurasalatV2ExecutionTeam"
            }, new RequestPendingOn
            {
                Id = new Guid("90746570-8b15-4e42-ac72-c2b1563a6b93"),
                NameAr = "وكيل المحافظ لرأس المال البشري",
                NameEn = "Deputy Governor of Human Capital",
                PendingOnCode = "EMSDeputyGovernorHC"
            },new RequestPendingOn
             {
                Id = new Guid("5f0b28ab-fd57-423c-96cc-c7fa982af3b4"),
                NameAr = "مدير المنافذ",
                NameEn = "Port Manager",
                PendingOnCode = "NEBRASPortManager"
            },new RequestPendingOn
             {
                Id = new Guid("d5c5e429-95c0-4f00-83dd-ed488c6901e4"),
                NameAr = "مدير إدارة التخطيط الأمني ",
                NameEn = "Security Director",
                PendingOnCode = "NEBRASSecurityDirector"
            },new RequestPendingOn
             {
                Id = new Guid("a4945e04-1259-4ff6-a817-1311d2a504d1"),
                NameAr = "المدير العام للمنافذ",
                NameEn = "Ports General Manager",
                PendingOnCode = "NEBRASPortsGM"
            },new RequestPendingOn
             {
                Id = new Guid("21ff60f9-2067-4d62-9b09-fd71758b2c17"),
                 NameAr = "فريق التنفيذ",
                   NameEn = "Execution Team",
                PendingOnCode = "NEBRASExecutionTeam"
            },new RequestPendingOn
             {
                Id = new Guid("3559ca00-412a-4342-8571-490bb404fb47"),
                 NameAr = "فريق الأمن السيبرانى",
                 NameEn = "Cyber Security",
                PendingOnCode = "NEBRASCyberSecurity"
            },new RequestPendingOn
             {
                Id = new Guid("ba6f8b8e-cb39-4140-bb87-1da4e4dbf0cc"),
                 NameAr = "فريق إدارة الوصول",
                    NameEn = "Access Management",
                PendingOnCode = "NEBRASAccessManagement"
            },new RequestPendingOn
             {
                Id = new Guid("31d659ee-6648-47ad-a12c-9bcf5e60cfb5"),
                NameAr = "المالك التقني للتطبيق",
                NameEn = "IT Application Owner",
                PendingOnCode = "NEBRASITApplicationOwner"
            },new RequestPendingOn
             {
                Id = new Guid("2f609f07-778c-4f84-a253-d2efe803506d"),
                NameAr = "المدير العام للمواهب",
                NameEn = "Talent and Performance General Manager",
                PendingOnCode = "JOTalentPerformanceGM"
            },new RequestPendingOn
             {
                Id = new Guid("5daef414-f55a-4bdd-a776-78659900fd9d"),
                NameAr = "مدير لجنة التغيير CAB",
                NameEn = "CAB Chairman",
                PendingOnCode = "CABChairman"
            },new RequestPendingOn
             {
                Id = new Guid("39a9c56f-5bf1-46c1-ba97-3da4b1fe160c"),
                NameAr = "Added User",
                NameEn = "Added User",
                PendingOnCode = "AddedUser"
            },new RequestPendingOn
             {
                Id = new Guid("e7371233-9b26-41a2-8549-71a583cccea2"),
                NameAr = "فريق تنسيق الحركة",
                NameEn = "Movement Coordination Team",
                PendingOnCode = "MovementCoordinationTeam"
            },new RequestPendingOn
             {
                Id = new Guid("5c82ecf2-3595-4271-a152-e41ff5e380ec"),
                NameAr = "مدير إدارة الحركة",
                NameEn = "Movement Management Manager",
                PendingOnCode = "MovementManagementManager"
            },new RequestPendingOn
             {
                Id = new Guid("89bf7220-805f-4556-b464-4b89b680ee0c"),
                NameAr = "فريق العمليات",
                NameEn = "Operations Team",
                PendingOnCode = "AssetOperationsTeam"
            },new RequestPendingOn
             {
                Id = new Guid("b154be50-ce93-4a9d-9cae-4e33c86d7f34"),
                NameAr = "مجموعة المخاطر",
                NameEn = "Risk Group",
                PendingOnCode = "RiskGroup"
            },new RequestPendingOn
             {
                Id = new Guid("109e55c0-7944-49a8-bdac-459d34970c34"),
                NameAr = "عضو لجنة التغيير CAB",
                NameEn = "CAB Member",
                PendingOnCode = "CABMember"
            },new RequestPendingOn
             {
                Id = new Guid("238df7be-5500-4df1-851d-dbf715b07417"),
                NameAr = "مالك الإجراء",
                NameEn = "Business Owner",
                PendingOnCode = "BusinessOwnerCAB"
            },new RequestPendingOn
             {
                Id = new Guid("0c98bc3c-56b2-42ed-aa98-664c052362b2"),
                NameAr = "وكيل المحافظ",
                NameEn = "Deputy Governor",
                PendingOnCode = "DeputyGovernor"
            },new RequestPendingOn
             {
                Id = new Guid("7c5a2ef2-34a4-4bef-a5d7-5e49c20f73d3"),
                NameAr = "مدير مقدم الطلب",
                NameEn = "Requester Director",
                PendingOnCode = "N3Manager"
            },new RequestPendingOn
             {
                Id = new Guid("eeee664e-2727-4f69-b177-9728c9bdb927"),
                NameAr = "مدير مقدم الطلب",
                NameEn = "Requester Director",
                PendingOnCode = "N2Manager"
            },new RequestPendingOn
             {
                Id = new Guid("cff415bb-2ade-4f49-9d3e-f8303eb5b32d"),
                NameAr = "مدير إدارة الهوية",
                NameEn = "Brand Director",
                PendingOnCode = "BrandDirector"
            },new RequestPendingOn
             {
                Id = new Guid("f302be0d-eb06-493b-b927-863d3e85531f"),
                NameAr = "مدير إدارة المحتوى",
                NameEn = "Content Director",
                PendingOnCode = "ContentDirector"
            },new RequestPendingOn
             {
                Id = new Guid("dee475f4-101f-48fa-b755-274aeb1d0009"),
                NameAr = "فريق إدارة الهوية",
                NameEn = "Brand Team",
                PendingOnCode = "BrandTeam"
            },new RequestPendingOn
             {
                Id = new Guid("47d4d814-3795-4419-a74e-a626acc5a1e5"),
                NameAr = "فريق إدارة المحتوى",
                NameEn = "Content Team",
                PendingOnCode = "ContentTeam"
            },new RequestPendingOn
            {
                Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589967"),
                NameAr = "مدقق تطوير المواهب",
                NameEn = "Talent Development Auditor",
                PendingOnCode = "TalentDevelopmentAuditor"
            },new RequestPendingOn
            {
                Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589963"),
                NameAr = "مراجع تطوير المواهب",
                NameEn = "Talent Development Reviewer",
                PendingOnCode = "TalentDevelopmentReviewer"
            },new RequestPendingOn
            {
                Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589964"),
                NameAr = "مراجع الشئوون المالية",
                NameEn = "Financial Affairs Auditor",
                PendingOnCode = "FinancialAffairsAuditor"
            },new RequestPendingOn
            {
                Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589965"),
                NameAr = "مدير إدارة تطوير المواهب",
                NameEn = "Talent Development Manager",
                PendingOnCode = "TalentDevelopmentManager"
            },new RequestPendingOn
            {
                Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589966"),
                NameAr = "قائد فريق تطوير المواهب",
                NameEn = "Talent Development Team Leader",
                PendingOnCode = "TalentDevelopmentTeamLeader"
            },new RequestPendingOn
             {
                Id = new Guid("bddb5fa8-3d6b-484c-a787-e757dd224c8f"),
                NameAr = "الشؤون الأمنية",
                NameEn = "Security Affairs",
                PendingOnCode = "SecurityAffairs"
            },new RequestPendingOn
             {
                Id = new Guid("75960604-ce2a-4ced-8df0-2f4cf271b612"),
                NameAr = "العمليات – التحصيل",
                NameEn = "Collection Operation",
                PendingOnCode = "CollectionOperation"
            },new RequestPendingOn
             {
                Id = new Guid("8d61e61b-4178-42c1-8ef1-4e91fa7505ab"),
                NameAr = "نائب الشؤون الأمنية",
                NameEn = "Deputy Security Affairs",
                PendingOnCode = "DeputySecurityAffairsEmpty"
            },new RequestPendingOn
            {
                Id = new Guid("ffc3ee2d-ebb3-46bf-b7d1-92a8781f05a9"),
                NameAr = "أنظمة رأس المال البشري وضمان الجودة",
                NameEn = "HRIS",
                PendingOnCode = "HRIS"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("2253605f-29fe-4e2b-9a68-d6840044fc67"),
                NameAr = "مدير عام الإدارة العامة للشركات الإستراتيجية",
                NameEn = "Strategic Partnership General Manager",
                PendingOnCode = "StPartnershipGM"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("6ebd0078-e25a-4b36-84a1-7382786974f8"),
                NameAr = "مدير إدارة الشركات الحكومية",
                NameEn = "Strategic Partnership Government Director",
                PendingOnCode = "StPartnershipGovernmentDirector"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("306241d3-1f06-4fa7-bd01-689ac0f86b2e"),
                NameAr = "مدير إدارة الشركات الخاصة",
                NameEn = "Strategic Partnership Private Director",
                PendingOnCode = "StPartnershipPrivateDirector"
            }
             ,new RequestPendingOn
             {
                Id = new Guid("b600cab2-114d-479e-96e4-65a48b0942ad"),
                NameAr = "مديرالشركات الخاصة",
                NameEn = "Strategic Partnership Private Manager",
                PendingOnCode = "StPartnershipPrivateManager"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("ee58dd27-d6b6-4690-bd53-a86d6dd22cd0"),
                NameAr = "مديرالشركات الحكومية",
                NameEn = "Strategic Partnership Government Manager",
                PendingOnCode = "StPartnershipGovernmentManager"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("90b1a3bb-a961-4d03-9fd5-942768716ea1"),
                NameAr = "إدارة مراقبة الشركات وتطويرها",
                NameEn = "Partnerships Monitoring and Improvement Department",
                PendingOnCode = "PartnershipsMonitoringAndImprovementDepartment"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("ab69c944-d9ac-4d85-8b21-18b954e4e200"),
                NameAr = "قطاع الشئون الأمنية",
                NameEn = "Security Affairs",
                PendingOnCode = "SecurityAffairUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("ca459cf9-da46-4e1f-8224-1e338a5f7c46"),
                NameAr = "قطاع الشئون القانونية والإلتزام",
                NameEn = "Legal & Enforcement",
                PendingOnCode = "LegalEnforcementUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("804d0485-b865-4703-a4cd-3bf1a060ded1"),
                NameAr = "قطاع الشئون الأمنية",
                NameEn = "Risk & Analytics",
                PendingOnCode = "RistAndAnalyticsUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("90768f4e-2e6a-4950-89d2-4dcb55625fb1"),
                NameAr = "قطاع العمليات",
                NameEn = "Operations",
                PendingOnCode = "OperationsUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("a307c607-e211-4987-a7bc-31921f9deb7d"),
                NameAr = "قطاع الأنظمة التقنية والرقمنه",
                NameEn = "IT & Digitization",
                PendingOnCode = "ItDigitizationUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("026132dd-8a5c-4ae0-b074-d08156c7b849"),
                NameAr = "وكالة الشئون الهندسية",
                NameEn = "Engineering Affairs",
                PendingOnCode = "EngineeringAffairsUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("dc7ec85d-29f8-47ab-a2b5-5a488912baff"),
                NameAr = "وكالة البحوث والإستشارات الزكوية",
                NameEn = "Resaerch & Zatca Advisory",
                PendingOnCode = "ResearchAnZatcaAdvisoryUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("50e160f1-1757-4e66-9636-f196ce849315"),
                NameAr = "وكالة رأس المال البشري",
                NameEn = "Human Capital",
                PendingOnCode = "HumanCapitalUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("699aec8d-bf0d-4047-b56c-c5c2f1cc8042"),
                NameAr = "وكالة الشئون المالية والإدارية",
                NameEn = "Finance & Administration",
                PendingOnCode = "FinanceAndAdministrationUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("4d8a3cb6-9374-4a69-9710-94d972c85c21"),
                NameAr = "وكالة التواصل المؤسسي و التوعية",
                NameEn = "Corporate Communications & awareness",
                PendingOnCode = "CorporateCommunicationsAndawarenessUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("e8986a2c-d0ac-4500-936e-2f4d5c1c4068"),
                NameAr = "قطاع الإستراتيجية وتيسير التجارة",
                NameEn = "Strategy And Trade Facilitation",
                PendingOnCode = "StrategyAndTradeFacilitationUnit"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("d3c7fa93-4c75-4cbf-a79a-eec646eff5a8"),
                NameAr = "التواصل المؤسسي",
                NameEn = "Communication department",
                PendingOnCode = "Communicationdepartment"
            }
            ,new RequestPendingOn
             {
                Id = new Guid("4980104c-bb09-437b-98c3-93d561421942"),
                NameAr = "المعين للموافقة",
                NameEn = "Approval List",
                PendingOnCode = "IRApprovalList"
            }
            };

        }

        public List<Entities.Entities.ServiceType> SeedServiceTypes()
        {
            return new List<Entities.Entities.ServiceType>
            {
                new Entities.Entities.ServiceType
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f980"),
                    Name = "HR"
                },
                new Entities.Entities.ServiceType
                {
                    Id = new Guid("36072dc7-39e8-4e5b-b416-1dec468a1151"),
                    Name = "IT"
                },
                new Entities.Entities.ServiceType
                {
                    Id = new Guid("5ba3c61b-a194-40dd-9926-36bbfd904154"),
                    Name = "Admin"
                }
            };
        }

        public List<VisibilityManagement> SeedVisibilityManagements()
        {
            return new List<VisibilityManagement>
            {
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.ErpSystem.ToString(),
                    NameAr = "نظام ال ERP",
                    NameEn = "ERP System"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.Gender.ToString(),
                    NameEn = "Gender",
                    NameAr = "النوع"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.Grade.ToString(),
                    NameEn = "Grade",
                    NameAr = "الدرجة"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.Nationality.ToString(),
                    NameEn = "Nationality",
                    NameAr = "الجنسية"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.Employee.ToString(),
                    NameEn = "Employee",
                    NameAr = "الموظفين"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.Domain.ToString(),
                    NameEn = "Domain",
                    NameAr = "النطاق"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.BlackList.ToString(),
                    NameEn = "Black List",
                    NameAr = "قائمة المحظورين"
                },
                new VisibilityManagement
                {
                    Id = VisibilityManagementEnum.WhiteList.ToString(),
                    NameEn = "White List",
                    NameAr = "قائمة المصرح لهم"
                }

            };
        }
        public List<ConsoleService> SeedConsoleServices()
        {
            return new List<Entities.Entities.ConsoleService>
            {
                new ConsoleService
                {
                    Id = new Guid("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3"),
                    NameAr = "تحديث البيانات",
                    NameEn = "Update Information",
                },
                    new ConsoleService
                {
                    Id = new Guid("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3"),
                    NameAr = "الإقرارات",
                    NameEn = "Declarations",
                },
                        new ConsoleService
                {
                    Id = new Guid("EA6343C2-D85B-4FF0-98FE-A7B98A95E5F3"),
                    NameAr = "التحصيل",
                    NameEn = "Collection",
                },
                            new ConsoleService
                {
                    Id = new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3"),
                    NameAr = "التسجيل",
                    NameEn = "Registration",
                },
                new ConsoleService
                {
                    Id = new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3"),
                    NameAr = "القيود",
                    NameEn = "Entries",
                },
                 new ConsoleService
                {
                    Id = new Guid("85DCA562-98A8-405B-87CA-C68500DC6FC1"),
                    NameAr = "التقسيط",
                    NameEn = "Installment",
                },
                new ConsoleService
                {
                    Id = new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B95E5F3"),
                    NameAr = "اصدار شهادة",
                    NameEn = "Certificate Issuing",
                },
                 new ConsoleService
                {
                    Id = new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b61022b"),
                    NameAr = "طلب الاجهزة",
                    NameEn = "Device Request",
                }
    };
        }
        public List<ConsoleGroup> SeedConsoleGroup()
        {
            return new List<ConsoleGroup>
            {
            new ConsoleGroup{ Id = new Guid("760314f6-1419-4704-921d-51077f6c571a"),Code=
                "CPUOfficers",NameEn = "Central Processing Unit (CPU)",NameAr = "وحدة المعالجة المركزية"},
            new ConsoleGroup{ Id = new Guid("71170cba-9c3d-473f-867f-028c9778033e"),Code= "CollectionOfficers", NameEn ="Collection", NameAr ="التحصيل"},
            new ConsoleGroup{Id = new Guid("9a35c911-df1e-4eff-a430-aeb2f46ab8cb"),Code="EntriesOfficers", NameEn ="Entries", NameAr ="القيود"},
            new ConsoleGroup{Id = new Guid("91af0cb5-6afa-463c-82b0-72d976f8feed"),Code="RegistrationOfficers", NameEn ="Registration",NameAr = "التسجيل"},
            new ConsoleGroup{Id = new Guid("1f861966-7295-4a9f-9ae6-eb9b1aa61ece"),Code= "CPUL2Officers", NameEn ="Central Processing Unit Level-2 (CPU L2) Support", NameAr ="وحدة المعالجة المركزية-2 (الدعم)"},
            new ConsoleGroup{Id = new Guid("ee72b1ba-c47c-47ea-9c7a-10959d31c5ab"),Code="CPUSectionhead", NameEn ="CPU Section Head", NameAr ="رئيس قسم المعالجة المركزية"},
            new ConsoleGroup{Id = new Guid("00b059de-d4c2-4407-83e7-04a35f8f8873"),Code="CPUDirector", NameEn ="CPU Director", NameAr ="مدير المعالجة المركزية"},
            new ConsoleGroup{Id = new Guid("b7ebd89f-a885-4229-bd6d-d8b81f334c11"),Code="AssetManagementGroup", NameEn ="Infrastructure Asset Management", NameAr ="إدارة أصول البنية التحتية"},
            new ConsoleGroup{Id = new Guid("3160583c-ad01-475f-bfed-5d94521ccbac"),Code="AssetDeliveryGroup", NameEn ="IT Operation – Asset Delivery", NameAr ="عمليات التقنية - تسليم الأصول"},
            };

        }
        public List<ConsoleServiceGroup> SeedConsoleServiceGroup()
        {
            return new List<ConsoleServiceGroup>
            {
                //Declarations
                new ConsoleServiceGroup{ Id=new Guid("a8618852-e442-473c-80e4-719b343513c4") ,
                    ConsoleServiceId =Guid.Parse("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3")
                , ConsoleGroupId  = Guid.Parse("760314f6-1419-4704-921d-51077f6c571a") },
                //Collection
                 new ConsoleServiceGroup{ Id=new Guid("2daaf349-cad1-4272-a6bb-88d6c196d3fb") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7B98A95E5F3") , ConsoleGroupId  = Guid.Parse("71170cba-9c3d-473f-867f-028c9778033e") },
                 //Registration
                 new ConsoleServiceGroup{ Id=new Guid("84c8e593-b23d-42b4-a5df-2f3bc85d76e5") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3")
                     , ConsoleGroupId  = Guid.Parse("91af0cb5-6afa-463c-82b0-72d976f8feed") },
                           new ConsoleServiceGroup{ Id=new Guid("97c655eb-545a-411c-8b9c-f1acfed224d8") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3")
                     , ConsoleGroupId  = Guid.Parse("760314f6-1419-4704-921d-51077f6c571a") },
                 //Entries
                 new ConsoleServiceGroup{ Id=new Guid("e7ddadee-47ae-4ee0-8f80-5f7263b750cf") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3")
                     , ConsoleGroupId  = Guid.Parse("9a35c911-df1e-4eff-a430-aeb2f46ab8cb") },
                 new ConsoleServiceGroup{ Id=new Guid("6ee4fe78-3d89-40ff-aa8f-c1f7b5a0c696") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3")
                     , ConsoleGroupId  = Guid.Parse("ee72b1ba-c47c-47ea-9c7a-10959d31c5ab") },
                 new ConsoleServiceGroup{ Id=new Guid("96eea0f8-70fc-413d-bbf3-76f531f1b84a") ,
                     ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3")
                     , ConsoleGroupId  = Guid.Parse("00b059de-d4c2-4407-83e7-04a35f8f8873") },
               
                 //Installment
                 new ConsoleServiceGroup{ Id=new Guid("811116c0-0ca4-4d50-96ac-e10d2f27dfd9") ,
                             ConsoleServiceId =Guid.Parse("85DCA562-98A8-405B-87CA-C68500DC6FC1")
                             , ConsoleGroupId  = Guid.Parse("9a35c911-df1e-4eff-a430-aeb2f46ab8cb") },

                 //Device Request
                 new ConsoleServiceGroup{ Id=new Guid("d2b39720-b2dc-4bc7-a214-12608a09e74b") ,
                             ConsoleServiceId =Guid.Parse("1a0914ac-079a-43dc-9dc2-ffcf6b61022b")
                             , ConsoleGroupId  = Guid.Parse("b7ebd89f-a885-4229-bd6d-d8b81f334c11") },
                 new ConsoleServiceGroup{ Id=new Guid("9a6533af-1937-42d8-94fb-1dc70621477f") ,
                             ConsoleServiceId =Guid.Parse("1a0914ac-079a-43dc-9dc2-ffcf6b61022b")
                             , ConsoleGroupId  = Guid.Parse("3160583c-ad01-475f-bfed-5d94521ccbac") },
            };
        }
        public List<ConsoleRequest> SeedConsoleRequest()
        {
            return new List<ConsoleRequest>
                    {
                //Update Information
                      new ConsoleRequest
                      {
                          Id=new Guid("aa9c8515-ebd7-4bdb-80fc-7b64ffd2d477"),
                          Code ="IssuingCertificate"
                          ,NameAr="اصدار شهادة",
                          NameEn = "Issuing a certificate",
                          ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3")

                      },
                           new ConsoleRequest
                      {
                          Id=new Guid("f24f3396-ce40-46da-9a07-5a5cc0b07774"),
                          Code ="UpdateRegistrationInformation"
                          ,NameAr="تحديث بيانات التسجيل",
                          NameEn ="Update registration information",
                          ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3")

                      },

                      new ConsoleRequest
                      {
                          Id=new Guid("a82ab2f6-5ef0-45cb-a21b-a34187febaef"),
                          Code ="CapitalAmendment"
                          ,NameAr="تعديل رأس المال",
                          NameEn = "Capital amendment",
                          ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3")

                      },

                    new ConsoleRequest
                    {
                    Id=new Guid("ddfa7151-c2c9-4bab-a42f-7742da9e362e"),
                    Code= "ModifyTheStartingOfProportionsPartners",
                    NameEn = "Modify the starting of proportions Partners",
                    NameAr=  "تعديل نسب الشركاء",
                    ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3")
                    },
                    new ConsoleRequest
                    {
                    Id=new Guid("207d9992-c17a-4c32-9864-125b46270cf1"),
                    Code= "EffectiveDateModification", NameEn ="Effective date modification",NameAr= "تعديل تاريخ النفاذ",
                     ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3")
                    },

                        //Declarations
         new ConsoleRequest{Id=new Guid("68a338c2-bdda-457d-90f6-097beb6a0203"),Code = "TransferfqtminVAT",
             NameEn = "Transfer from quarter to monthly in VAT",
             NameAr = "التحويل من ربعي إلى شهري في ضريبة القيمة المضافة",
             ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3")},
        new ConsoleRequest{Id=new Guid("c29b4e47-1bb9-4fd4-ab5f-3ac232e1d98d"),Code ="TransferfetAccounts",
            NameEn = "Transfer from estimated to accounts",
            NameAr ="التحويل من تقديري إلى حسابات",
            ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3")},
        new ConsoleRequest{Id=new Guid("dcd19710-bed4-41d3-98ea-e0a1beed5bab"),Code ="DeclarationIssuingAmendment",
            NameEn = "Declaration Issuing/Amendment",
            NameAr = "إصدار أو تعديل إقرار",
            ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3")},
       new ConsoleRequest{Id=new Guid("5091c7f4-cb7d-487a-aa53-4d49bcddebaa"),Code ="DeleteAdeclaration",
           NameEn =  "Delete a declaration",
           NameAr = "حذف إقرار",
           ConsoleServiceId = Guid.Parse("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3") },

       new ConsoleRequest{Id=new Guid("1bb4057d-cfdb-4d07-83be-cd9fdbcdfcc1"),Code ="closecollection",
           NameEn = "Close a collection case request",
           NameAr ="طلب إقفال حالة تحصيل", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7B98A95E5F3")},
        new ConsoleRequest {Id=new Guid("2b7c1605-2d5a-4d87-932d-c3c5ecebd668"), Code = "CancellationInstallmentPlan",
            NameEn = "Cancellation of the installment plan due to the presence of an examination status for the declaration",
            NameAr ="إلغاء خطة التقسيط لوجود حالة فحص للإقرار",  ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7B98A95E5F3") },

    

        #region Registration
        new ConsoleRequest {Id=new Guid("beb63039-288c-43f1-97e7-084968a4785a"), Code = "ExciseRPDT",
            NameEn = "Excise registration PDT",NameAr = "تسجيل في الضريبة الانتقائية", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3") },
            new ConsoleRequest {Id=new Guid("0fab2440-52d1-4bf3-853b-36d1cae4e385"), Code = "TINVAT", NameEn = "TIN & VAT registration PDT", NameAr = "تسجيل رقم مميز وضريبة القيمة المضافة", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3") },
         new ConsoleRequest {Id=new Guid("c9dccc8e-d07c-4b53-9080-2afd0b764831"), Code = "ReactivateVAT", NameEn = "Reactivate VAT Registration PDT", NameAr = "إعادة تفعيل ضريبة القيمة المضافة",ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3")},
        new ConsoleRequest {Id=new Guid("fcf2a6ad-9d9c-4c85-a450-cc046389e6db"), Code = "ReactivateExcise", NameEn = "Reactive Excise Registration PDT", NameAr = "إعادة تفعيل التسجيل في الضريبة الانتقائية",ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3") },
        new ConsoleRequest { Id=new Guid("0e63b346-0f19-40e6-9bff-3abf5ac5ae19"),Code = "ReactivateTIN", NameEn = "Reactivate TIN Registration PDT", NameAr = "إعادة تفعيل رقم مميز", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3") },
       new ConsoleRequest {Id=new Guid("f05e5f07-39f8-454f-b9af-ccfb4473c53d"), Code = "VATRegistration", NameEn = "VAT Registration PDT", NameAr = "تسجيل ضريبة القيمة المضافة", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3")},
      new ConsoleRequest { Id=new Guid("7b8aca32-3dd5-4383-996a-905207400f9d"),Code = "TINRegistration", NameEn = "TIN Registration PDT", NameAr = "تسجيل رقم مميز", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3")},
        #endregion

        #region Entries
         new ConsoleRequest {Id=new Guid("cc23cccb-ce16-498d-99c8-d5c011b761b7"), Code = "MaintenanceTaxpayersAccounts", NameEn = "Maintenance taxpayers accounts", NameAr = "صيانة حسابات المكلفين", ConsoleServiceId =Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3") },
       new ConsoleRequest {Id=new Guid("3d02a9f6-94a5-41a1-a23e-5e68e0d938f5"), Code = "EntriesInsertionAndCancelation", NameEn = "Entries insertion and cancelation", NameAr = "إدراج وإلغاء القيود", ConsoleServiceId = Guid.Parse("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3") },
        #endregion

        #region Installment
         new ConsoleRequest{ Id=new Guid("202057a0-3997-4573-a875-ecad3a0f487a"),Code = "ApprovedInstallmentPlanInsertion", NameEn = "Approved installment plan insertion", NameAr = "إدراج خطة تقسيط معتمدة", ConsoleServiceId = Guid.Parse("85DCA562-98A8-405B-87CA-C68500DC6FC1")}
        #endregion
    };
        }
        public List<ScoringEngineConfigurations> SeedScoreEngineConfig()
        {
            return new List<ScoringEngineConfigurations>
            {
                new ScoringEngineConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                    ScoringEnginConfigDetail = "",
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<TieBreakCriteriaConfigurations> SeedTieBreakConfig()
        {
            return new List<TieBreakCriteriaConfigurations>
            {
                new TieBreakCriteriaConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                    TieBreakCriteriaConfigDetail = "",
                    TotalPercentageOfLevelEducation = 30,
                    AveragePercentagePerformanceLastTwoYear = 40,
                    TotalPercentageYearOfExperienceInZatca=30,
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }
        public List<InterviewAssessmentWeightageConfigurations> SeedInterviewAssessmentWeightageConfig()
        {
            return new List<InterviewAssessmentWeightageConfigurations>
            {
                new InterviewAssessmentWeightageConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                    EvaluationsTechnicalAndBehavioral = 30,
                    PersonalInterviews = 70,
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<GeneralSettingsConfigurations> SeedGeneralSettingsConfig()
        {
            return new List<GeneralSettingsConfigurations>
            {
                new GeneralSettingsConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                    JobVacanciesInCurrnetDept = 15,
                    AllowedNumOfJobApplication = 3,
                    MinNumOfCandidates = 3,
                    NumOfActiveApplicationAtTime = 3,
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<InterviewEvaluationTemplateConfigurations> SeedInterviewTempConfig()
        {
            return new List<InterviewEvaluationTemplateConfigurations>
            {
                new InterviewEvaluationTemplateConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                    InterviewTempDetails = "",
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<ParamAppliedDuringSmartMatchJobConfigurations> SeedParamAppliedDuringSmartMatchJobConfig()
        {
            return new List<ParamAppliedDuringSmartMatchJobConfigurations>
            {
                new ParamAppliedDuringSmartMatchJobConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                    JobFamily=false,
                    YearsOfExperience=true,
                    Education=true,
                    Competency=true,
                    CompetencyMatchPercentage=3,
                    NumOfCompetencyForMatching=3,
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<SmartJobMatchingNotificationsConfigurations> SeedSmartJobMatchingNotificationsConfig()
        {
            return new List<SmartJobMatchingNotificationsConfigurations>
            {
                new SmartJobMatchingNotificationsConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                    Email=true,
                    DiwanInbox=false,
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }


        public List<SLARequirementsConfigurations> SeedSLARequirementsConfig()
        {
            return new List<SLARequirementsConfigurations>
            {
                new SLARequirementsConfigurations
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                    SLARequirementDetails="",
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        public List<TemporaryAssignmentConfiguration> SeedTemporaryAssignmentConfiguration()
        {
            return new List<TemporaryAssignmentConfiguration>
            {
                new TemporaryAssignmentConfiguration
                {
                    Id = new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                    MaxWorkDayOfTransfer= 7,
                    MaxNumberOfTransfer = 5,
                }
            };
        }
        //public List<GeneralConfiguration> SeedGeneralConfiguration()
        //{
        //    return new List<GeneralConfiguration>
        //    {
        //        new GeneralConfiguration
        //        {
        //            Id = new Guid ("795753f0-7909-452b-af93-9be9e411c308"),
        //            MinGrade = 15,
        //            MaxNoAssignmentsPerYear = 3,
        //            NoDaysBeforeEnd = 3,
        //            MaxPercentagePerDept = 3
        //        }
        //    };
        //}

        public List<EMSGeneralConfiguration> SeedEMSGeneralConfiguration()
        {
            return new List<EMSGeneralConfiguration>
            {
                new EMSGeneralConfiguration
                {
                    Id = new Guid ("795753f0-7909-452b-af93-9be9e411c308"),
                    MinGrade = 3,
                    MaxNoAssignmentsPerYear = 3,
                    NoDaysBeforeEnd = 3,
                    MaxPercentagePerDept = 15
                }
            };
        }

        public List<EMSMobilityEngineConfiguration> SeedMobilityEngineConfiguration()
        {
            return new List<EMSMobilityEngineConfiguration>
            {
                new EMSMobilityEngineConfiguration
                {
                    Id= new Guid("6b66d5ea-6ca7-4375-8828-d944579df410"),
                    PositionTitle= false,
                    MobilityIndex= true,
                    Grade= true,
                    //LimitNoOfEmployeesPerDepartment= true,
                    Department= false,
                    //DummyDemographics= true,
                    EmployeeCurrentPort= false,
                    PreviousEmpViolationAtDestinationPort= false,
                    EmpPreferredPort= true,
                    //PortCPriority= true,
                    EmpExemptedFromRotation= false,
                    LimitOnNoOfSwapsPerEmp= true,
                    MaxNoOfSwapsPerEmp= 3,
                    ExemptionPeriod=12,
                    MaxPerDept=10,
                    MinGrade="33"

                }
            };
        }
        public List<EMSMobilityIndexConfiguration> SeedEMSMobilityIndexConfiguration()
        {
            return new List<EMSMobilityIndexConfiguration>
            {
                new EMSMobilityIndexConfiguration
                {
                    Id = new Guid("bb5509d71f2a44358ea28f1845d53a9b"),
                    EMSMobIndexConfigDetail = "",
                    IsDeleted = false,
                    ModifiedDate=null
                }
            };
        }

        #region EMSSuperDelegation
        public List<EMSService> SeedEMSServices()
        {
            return new List<EMSService>
            {
                new EMSService
                {
                    Id = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    NameEn = "Internal Job Request",
                    NameAr = "طلب وظيفة داخلية"
                },
                new EMSService
                {
                    Id = new Guid("5D3F284E-08B4-4162-9616-6354595B0026"),
                    NameEn = "Apply for Internal Job",
                    NameAr = "التقدم لوظيفة داخلية"
                }
            };
        }

        public List<EMSGroup> SeedEMSGroups()
        {
            return new List<EMSGroup>
            {
                new EMSGroup
                {
                    Id = new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"),
                    NameAr = "شريك الأعمال لرأس المال البشري",
                    NameEn = "HR Business Partner",
                    Code = "EMSHRBusinessPartner"
                },
                new EMSGroup
                {
                    Id = new Guid("6EEA2D4B-8BBD-6545-BDEC-0410111E23DB"),
                    NameAr = "المدير المباشر",
                    NameEn = "Direct Manager",
                    Code = "DM"
                },
                new EMSGroup
                {
                    Id = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                    NameAr = "اخصائي التوظيف",
                    NameEn = "Recruiter",
                    Code = "Recruiter"
                },
                new EMSGroup
                {
                    Id = new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"),
                    NameAr = "أكاديمية الزكاة",
                    NameEn = "Zatca Academy",
                    Code = "ZATCAAcademy"
                },
                 new EMSGroup
                {
                    Id = new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"),
                    NameAr = "لجنة التقييم",
                    NameEn = "Evaluation Committee",
                    Code = "InterviewPanel"
                },
                new EMSGroup
                {
                    Id = new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"),
                    NameAr = "مدير التوظيف",
                    NameEn = "Hiring Manager",
                    Code = "HiringManager"
                },
                new EMSGroup
                {
                    Id = new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"),
                    NameAr = "المدير العام للقطاع",
                    NameEn = "GM of Business Unit",
                    Code = "GMOfHiringManager"
                },
                new EMSGroup
                {
                    Id = new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"),
                    NameAr = "نائب المحافظ عن القطاع",
                    NameEn = "Deputy Governor of Business Unit",
                    Code = "DeputyGovernorOfHiringManager"
                },
                new EMSGroup
                {
                    Id = new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                    NameAr = "وحدة التحري الأمني",
                    NameEn = "Security Unit",
                    Code = "SecurityUnit"
                },
                new EMSGroup
                {
                    Id = new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"),
                    NameAr = "فريق التعويضات",
                    NameEn = "Compensation Team",
                    Code = "EMSCompensation"
                },
                new EMSGroup
                {
                    Id = new Guid("66466cef-764b-4e52-916a-818fae15fe4b"),
                    NameAr = "مدير التعويضات",
                    NameEn = "Compensation Manager",
                    Code = "EMSCompensationTeamManager"
                },
                new EMSGroup
                {
                    Id=new Guid("882ea42e-1881-4b1d-b191-94124088eb11"),
                    NameAr = "المدير العام للمواهب والأداء",
                    NameEn = "GM of Talent & Performance",
                    Code = "EMSGMTalentManagementAndPerformance"
                },
                new EMSGroup
                {
                    Id = new Guid("6153118E-33F3-456A-8BDD-210D506C754D"),
                    NameAr = "نائب المحافظ",
                    NameEn = "Deputy Governor HR",
                    Code = "EMSDeputyGovernorHR"
                },
                new EMSGroup
                {
                    Id = new Guid("D19920E5-871E-41CC-863D-6ADE504DDF22"),
                    NameAr = "المحافظ",
                    NameEn = "Governor",
                    Code = "GOVERNOR"
                },

            };
        }
        public List<EMSServiceGroup> SeedEMSServiceGroups()
        {
            return new List<EMSServiceGroup>
            {
                new EMSServiceGroup
                {
                    Id = new Guid("76080136-de21-444a-8d41-5101f7288ce2"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("3840111d-aba3-4964-9f1d-fdac8440146f"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("8ceb1429-dbaa-4427-a0c8-60d550a7247d"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("6901a8fe-25bb-4557-912b-edb35490e919"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("00f5df76-7d34-4251-9eef-67f30ad60741"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("92a564a6-d28c-42b0-b384-8129c1592ccb"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("773276b2-cfd8-46f0-a884-b82753f714f4"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("8d2f74f5-1068-478b-8d53-9f5344c2a486"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("66466cef-764b-4e52-916a-818fae15fe4b"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("7f7d81ce-c9fd-429e-ab9b-9b006542f871"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("882ea42e-1881-4b1d-b191-94124088eb11"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("634b4a07-951b-4b3a-bf26-00de74080c5e"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("6153118E-33F3-456A-8BDD-210D506C754D"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("cd5fb8fb-8821-441b-891a-2da5e8a1b953"),
                    EMSServiceId = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049"),
                    EMSGroupId = new Guid("D19920E5-871E-41CC-863D-6ADE504DDF22"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("1165b944-76f8-4888-bfc7-313bb6bc2f2f"),
                    EMSServiceId = new Guid("5D3F284E-08B4-4162-9616-6354595B0026"),
                    EMSGroupId = new Guid("6EEA2D4B-8BBD-6545-BDEC-0410111E23DB"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("d2544d83-cef5-48fd-9e6d-48a894af56ea"),
                    EMSServiceId = new Guid("5D3F284E-08B4-4162-9616-6354595B0026"),
                    EMSGroupId = new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("8f6f614c-8eff-4d23-95e5-05a02658ea9c"),
                    EMSServiceId = new Guid("5D3F284E-08B4-4162-9616-6354595B0026"),
                    EMSGroupId = new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"),
                },
                new EMSServiceGroup
                {
                    Id = new Guid("d0421c58-c030-42fc-af1c-b0ba4bd2213e"),
                    EMSServiceId = new Guid("5D3F284E-08B4-4162-9616-6354595B0026"),
                    EMSGroupId = new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"),
                },
            };
        }
        #endregion

    }
}