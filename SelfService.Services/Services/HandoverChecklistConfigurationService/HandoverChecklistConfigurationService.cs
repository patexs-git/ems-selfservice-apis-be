using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Services.Services.OnboardingChecklistConfigurationService;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices;
using SelfService.Services.Services.HandoverChecklistConfigurationService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using SelfService.Domain.IntegrationUrls;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using Microsoft.Extensions.Configuration;
using System.Threading;
using System.Linq;

namespace SelfService.Services.Services.HandoverChecklistConfigurationService
{
    public class HandoverChecklistConfigurationService :
        CrudService<HandoverChecklistConfiguration, AddHandoverChecklistConfigurationDto, HandoverChecklistConfigurationDto>,
        IHandoverChecklistConfigurationService
    {
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        public HandoverChecklistConfigurationService(
                        IServiceBaseParameter<HandoverChecklistConfiguration, Guid?> parameters,
            MicroServicesUrls urls,
            ISelfServiceValidation selfServiceValidation,
            IConfiguration configuration,
            IUserCacheService userCacheService) : base(parameters)
        {
            _urls = urls;
            _selfServiceValidation = selfServiceValidation;
            _configuration = configuration;
            _userCacheService = userCacheService;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
        }

        public async Task<ServiceOutput> GetAllHandoverItems(HandoverChecklistFilterRequestModel model)
        {
            var query = Repository.GetAll()
                .Where(el => el.TaskNameEn != null && el.TaskNameAr != null)
                .OrderByDescending(el => el.CreatedDate).Skip(model.Skip).Take(model.Take).ToList();
            var totalCount = Repository.GetAll().Count();

            var data =
                Mapper.Map<IEnumerable<HandoverChecklistConfiguration>, IEnumerable<HandoverChecklistConfigurationDto>>(
                    query);
            //return GetResponse(data);
            return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var query = (await Repository.FindAllAsync(x => x.Id == id)).First();

            var data = Mapper.Map<HandoverChecklistConfiguration, HandoverChecklistConfigurationDto>(query);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> AddHandoverAsync(AddHandoverChecklistConfigurationDto model)
        {
            var isHandoverNameAr = await Repository.Any(el =>el.TaskNameAr == model.TaskNameAr);
            var isHandoverNameEn = await Repository.Any(el => el.TaskNameEn == model.TaskNameEn);

            if (isHandoverNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_34",false);
            }
            if (isHandoverNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_35", false);
            }

            var result = await AddAsync(model);
            return GetResponse(result, "SUCCESS_09");
        }

        public async Task<ServiceOutput> DeleteHandoverAsync(Guid id)
        {
            var result = DeleteAsync(id);
            return GetResponse(result, "SUCCESS_11");
        }

        //public Task<ServiceOutput> UpdateAsync(HandoverChecklistConfigurationDto model)
        //{
        //    return null;
        //    //var result = await UpdateAsync(model);
        //    //return GetResponse(result);
        //}

        public async Task<ServiceOutput> UpdateHandoverAsync(AddHandoverChecklistConfigurationDto model)
        {
            var isHandoverNameAr = await Repository.Any(x =>x.TaskNameAr == model.TaskNameAr && x.Id != model.Id);
            var isHandoverNameEn = await Repository.Any(x => x.TaskNameEn == model.TaskNameEn && x.Id != model.Id);

            if (isHandoverNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_36",false);
            }
            if (isHandoverNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_37", false);
            }

            var result = await UpdateAsync(model);
            return GetResponse(result, "SUCCESS_10");
        }

    }
}
