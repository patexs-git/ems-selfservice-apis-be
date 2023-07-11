using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Entities.Consts
{
    public class Constants
    {
        public const byte NameLength = 120;
        public const byte FKMaxLength = 40;
        public const byte MaxLength20Validation = 20;
        public const string SavingServiceName = "SavingsDeductionsRequest"; //BusinessServiceName
        public const string SavingServiceId = "BC76EC23-F838-4398-827D-FAE2C15104AC"; //BusinessServiceName

        public const string ExternalDataSharingServiceName = "ExternalDataSharingServices"; //BusinessServiceName

        public const string DateFormat = "d/M/yyyy";
        public const string Approved = "Approve";
        public const string AutoReject = "AUTO_REJECT";
        public const string SavingDeductionEmailTemplateCode = "Saving_Deduction_Transactions";
        public const string SavingDeductionServiceId = "679A3EB5-8F84-4E67-B80F-80925EC3122B";
        public const short MaxLength500Validation = 500;
        public const short MaxLength1000Validation = 1000;
        public const string EDSEntityType = nameof(EDSEntityType);
        public const string EDSRequestType = nameof(EDSRequestType);
        public const string EDSReportDuration = nameof(EDSReportDuration);
        public const string EDSBoolean = nameof(EDSBoolean);
    }
}
