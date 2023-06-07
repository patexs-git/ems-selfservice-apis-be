using SelfService.Integration.Repositories.UserRepository.Dtos;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.Services.UserServices
{
    public interface IUserCacheService
    {
        Task<EmployeeInfoDto> RestoreUserFromCache(string userEmail, Language languageCode);
        //Task<string> RestorePersonId(string userEmail, Language languageCode);


    }
}
