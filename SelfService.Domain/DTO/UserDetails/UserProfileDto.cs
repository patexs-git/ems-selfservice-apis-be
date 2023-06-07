using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
    public class UserProfileDto
    {
        public UserADDto UserAD { get; set; }

        public UserERPDto UserERP { get; set; }
    }
}
