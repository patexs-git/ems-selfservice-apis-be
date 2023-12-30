using System.Collections.Generic;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{

    public class PositionDetailsCode
    {
        public string code { get; set; }
    }

    public class UsersInfoList
    {
        public UserInfo userInfo { get; set; }
        public PositionDetailsCode businessUnit { get; set; }
        public PositionDetailsCode division { get; set; }
        public PositionDetailsCode department { get; set; }
    }

    public class UserInfo
    {
        public string id { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
    }


}