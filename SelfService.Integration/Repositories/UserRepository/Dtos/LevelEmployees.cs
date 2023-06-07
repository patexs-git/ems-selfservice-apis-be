using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{

    public class LevelEmployeesDto
    {
        public Header header { get; set; }
        public DataDto data { get; set; }
    }
    public class DataDto
    {
        public List<DynamicRole> dynamicRoles { get; set; }
    }

    public class Division
    {
        public string code { get; set; }
        public string name { get; set; }
    }

    public class DynamicRole
    {
        public DynamicRoleDetails dynamicRoleDetails { get; set; }
        public string baseObjectType { get; set; }
        public Resolver resolver { get; set; }
        public Division division { get; set; }
    }

    public class DynamicRoleDetails
    {
        public string assignmentId { get; set; }
        public string externalCode { get; set; }
        public string name { get; set; }
    }

   

    public class Resolver
    {
        public string type { get; set; }
        public string person { get; set; }
    }


}
