using SelfService.Integration.Repositories.UserRepository;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using Youxel.Dtos;
using Youxel.Helpers.Regex;
using Youxel.Caching.Redis;
using Microsoft.Extensions.Logging;
using System;

namespace SelfService.Services.Services.UserServices
{
    public class UserCacheService : IUserCacheService
    {
        private readonly string _domain = "gazt";
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserCacheService> _logger;
        public UserCacheService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor, ILogger<UserCacheService> logger)
        {
            _userRepository = userRepository;
            _domain = httpContextAccessor?.HttpContext?.User?.FindFirst(t => t.Type == "userdomain")?.Value;
            _logger = logger;
        }

        public async Task<EmployeeInfoDto> RestoreUserFromCache(string email,  Language language)
        {
            var userId = Regex.GetUserId(email).ToLower();
            EmployeeInfoDto result = new EmployeeInfoDto();
            try
            {
                result = RedisCacheHelper.GetT<EmployeeInfoDto>(userId);

                if (result?.EmployeeId != null)
                {
                    return result;
                }
                //_logger.LogInformation($"User not found in Redis cache with userId:{userId}");
                result = await _userRepository.UserInfo(userId,  _domain, language);
            }
            catch(Exception ex)
            {
                result = await _userRepository.UserInfo(userId, _domain, language);
            }

            return result;
        }

        //public async Task<string> RestorePersonId(string userEmail, Language languageCode)
        //{

        //    var userId = Regex.GetUserId(userEmail).ToLower();
        //    var result =RedisCacheHelper.GetT<FullProfileDto>(userId) ?? await _userRepository.GetUserDetails(userEmail, languageCode);
        //    return result?.PersonId;
        //}


    }
}
