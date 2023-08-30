using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Helpers.EMS.EMSReport
{
    public static class ServicesTypes
    {
        public static Guid InternalJobPosting = new Guid("43BC92F9-613E-44FB-ADEA-D517A4F85049");
        public static Guid TransferProcess =  new Guid("76ef4a3f-6b67-4575-be39-a36bf3e0f3e0");
        public static DateTime DefaultDateTimeForTransferProcess = new DateTime(DateTime.Today.Year, 1, 1);
        public static Guid TemporaryAssignment = new Guid("45C635E2-F8B9-4EE9-80C4-C5D8141E8D59");
        public static Guid ExceptionalTransfer = new Guid("76EF4A3F-6B67-4575-BE39-A36BF3E0F3E1");
        public static Guid FillingVacancy = new Guid("76EF4A3F-6B67-4575-BE39-A36BF3E1F3E2");
        public static Guid RotationExtension = new Guid("87BFFE81-463B-46AD-85EF-F037E78470A7");
        public static Guid AllInternalJobs = new Guid("5D3F284E-08B4-4162-9616-6354595B0026");
        public static List<string> FilteringStatus = new List<string> { "IN_PROGRESS", "REJECTED", "COMPLETED" };
        public static Guid RotationProcess = new Guid("387bb42f-eca1-4489-aa9a-95a0edcbe3fa");
    }
}
