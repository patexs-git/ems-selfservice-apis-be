using SelfService.Domain.DTO.UserDetails;
using System;
using System.Collections.Generic;
using Youxel.Dtos.ADUserInfo;
using Youxel.Dtos.ERPUserInfo;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{

    public class EmployeeInfoDto
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string PersonId { get; set; }
        public string Name { get; set; }
        public string GivenName { get; set; }
        public string NameEn { get; set; }
        public string JobTitle { get; set; }
        public string Mail { get; set; }
        public string DisplayNameErp { get; set; }
        public string DepartmentName { get; set; }
        public string? BusinessUnit { get; set; }
        public string Phone { get; set; }
        public string Photo { get; set; }
        public bool IsActive { get; set; }
        public string MailNickname { get; set; }
        public string Domain { get; set; }
        public string ERPEmployeeId { get; set; }
        public List<string> Permissions { get; set; }
        public UserProfileInfoERPDto UserProfileInfoErp { get; set; }

        public UserProfileInfoADDto UserProfileInfoAd { get; set; }
        public UserProfileCustomInfoErpDto UserProfileCustomInfoERP { get; set; }

        public static implicit operator EmployeeInfoDto(CacheEmployeeDto v)
        {
            throw new NotImplementedException();
        }
    }
}

