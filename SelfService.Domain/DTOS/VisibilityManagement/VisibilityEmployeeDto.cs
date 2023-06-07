using System.Collections.Generic;
using SelfService.Domain.DTOS.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTOS.VisibilityManagement
{
    public class VisibilityEmployeeDto
    {
        [SwaggerSchema("Is service visibility of all Employees")]
        public bool IsAll { get; set; }

        [SwaggerSchema("Is service visibility not for all Employees this list will not be null")]
        public IEnumerable<EmployeeOutputDto> Employees { get; set; }
    }
    public class VisibilityBlackListDto
    {
        [SwaggerSchema("Is service visibility of all Employees")]
        public bool None { get; set; }

        [SwaggerSchema("Is service visibility not for all Employees this list will not be null")]
        public IEnumerable<EmployeeOutputDto> Employees { get; set; }
    } 
    public class VisibilityWhiteListDto
    {
        [SwaggerSchema("Is service visibility of all Employees")]
        public bool Non { get; set; }

        [SwaggerSchema("Is service visibility not for all Employees this list will not be null")]
        public IEnumerable<EmployeeOutputDto> Employees { get; set; }
    }
   
    public class VisibilityEmployeesListDto
    {
        public List<string> UsernamesList { get; set; }
    }
   
}