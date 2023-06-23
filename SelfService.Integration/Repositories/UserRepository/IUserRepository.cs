using System.Collections.Generic;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.ADUserInfo;

namespace SelfService.Integration.Repositories.UserRepository
{
   public interface IUserRepository
    {
        Task<EmployeeInfoDto> UserInfo(string username, string domain, Language lang);
        Task<IEnumerable<UserProfileInfoADDto>> GetUsersByIds(IEnumerable<string> employeeIds,
            Language language = Language.En);
        Task<IEnumerable<EmployeeInfoDto>> GetEmployeesByEmails(List<string> emails , Language lang);
        Task<List<DynamicRole>> GetEmployeesByLevel(int level);
        Task<bool> VisibilityValid(string url, string userMail);
        Task<EmployeeNLevelDto> GetNLevelsDetails(string usermail);
        Task<EmployeeInfoDto> ProfileDetails(string username, Language lang);
    }
}
