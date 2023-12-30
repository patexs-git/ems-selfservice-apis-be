using SelfService.Domain.DTO.Leaves;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.RequestsValidationIntegRepository
{

    public class PositionDetailsCode
    {
        public string code { get; set; }
        public string enName { get; set; }
        public string arName { get; set; }
    }

    public class UserDepartmentInfo
    {
        public UserInfo userInfo { get; set; }
        public PositionDetailsCode businessUnit { get; set; }
        public PositionDetailsCode division { get; set; }
        public PositionDetailsCode department { get; set; }
    }
    public class UsersInDepartmentDto
    {
        public Header Header { get; set; }
        public List<UserDepartmentInfo> Data { get; set; }
        
    }

    public class UserInfo
    {
        public string id { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
    }


}