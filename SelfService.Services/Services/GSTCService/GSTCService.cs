using System.Collections.Generic;
using System.Linq;

namespace SelfService.Services.Services.GSTCService
{
    public class GSTCService : IGSTCService
    {
        private static List<string> gstcServices = new List<string>() {
                "ExtendExpiryDate",//Request Entitlement and Retirement Service
                "CreateNewUser",//Request Entitlement and Retirement Service
                "UpdateUserInformation",//Request Entitlement and Retirement Service
                "UserAccountTermination",//Request Entitlement and Retirement Service
                "BIDataRequest",//Request Data Warehouse Service
                "EmailRequest",//Request Email Service
                "SoftwareRequest",// Software Support (Adobe + Other)
                "MSOfficeSupport",// Software Support
                "EmailSupport",// Software Support
                "ApplicationSupport",//ZATCA application Support
                "MobileDeviceSupport",//Mobile Device Support
                "NetworkSupport",//Network Support
                "InfoSecuritySupport",//Information Security Support
                "SystemsandServers",//Request Systems and Servers Service
                "DBRequest",//Request Systems and Servers Service
                "DevicesRequest",//Request New Hardware and Accessories
                "DataCenterAccess" //Request Data Center Access
            };
        public bool IsBusinessServiceHasGSTC(string businessServiceId)
        {
            return gstcServices.Any(ser => ser == businessServiceId);
        }
    }
}
