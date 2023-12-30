using System.Collections.Generic;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.ADUserInfo;
using SelfService.Integration.Repositories.RequestsValidationIntegRepository;

namespace SelfService.Integration.Repositories.UserRepository
{
   public interface IRequestsValidationIntegRepository
    {
        Task<IEnumerable<UserDepartmentInfo>> GetEmployeesUnderDepartmentCode(string departmentCode);
       
    }
}
