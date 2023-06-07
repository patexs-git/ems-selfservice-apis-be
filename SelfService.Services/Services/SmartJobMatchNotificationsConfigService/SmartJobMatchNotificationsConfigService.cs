using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SmartJobMatchNotificationsConfigService.Dto;
using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SmartJobMatchNotificationsConfigService
{
    public class SmartJobMatchNotificationsConfigService : CrudService<SmartJobMatchingNotificationsConfigurations, EditSmartJobMatchNotificationsConfigDto, SmartJobMatchNotificationsConfigDto>, ISmartJobMatchNotificationsConfigService
    {
        #region fields

        private readonly ILogger<SmartJobMatchNotificationsConfigService> _logger;

        #endregion fields
        public SmartJobMatchNotificationsConfigService(IServiceBaseParameter<SmartJobMatchingNotificationsConfigurations, Guid?> parameters,
        ILogger<SmartJobMatchNotificationsConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }
        public async Task<ServiceOutput> EditSmartJobMatchNotificationsConfig(EditSmartJobMatchNotificationsConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditSmartJobMatchNotificationsConfigDto
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    Email = oldEntity.Email,DiwanInbox = oldEntity.DiwanInbox,
                    IsDeleted = true
                };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }


        public async Task<ServiceOutput> GetAllSmartJobMatchNotificationsConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<SmartJobMatchingNotificationsConfigurations, SmartJobMatchNotificationsConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
