using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Domain.IntegrationUrls;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using Microsoft.Extensions.Configuration;
using System.Threading;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.OnboardingChecklistConfigurationService
{
    public class OnboardingChecklistConfigurationService:
        CrudService<OnboardingChecklistConfiguration, AddOnboardingChecklistConfigurationDto, OnboardingChecklistConfigurationDto>,
        IOnboardingChecklistConfigurationService
    {
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        public OnboardingChecklistConfigurationService(
            IServiceBaseParameter<OnboardingChecklistConfiguration, Guid?> parameters,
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
        public async Task<ServiceOutput> GetAllOnboardingConfig(OnboardingFilterRequestModel model)
        {
            var query = Repository.GetAll()
               .Where(el => el.TaskNameEn != null && el.TaskNameAr != null)
               .OrderByDescending(el => el.CreatedDate).Skip(model.Skip).Take(model.Take).ToList();
            var totalCount = Repository.GetAll().Count();

            var data =
                Mapper.Map<IEnumerable<OnboardingChecklistConfiguration>, IEnumerable<OnboardingChecklistConfigurationDto>>(
                    query);
            return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var query = (await Repository.FindAllAsync(x => x.Id == id)).First();

            var data = Mapper.Map<OnboardingChecklistConfiguration, OnboardingChecklistConfigurationDto>(query);
            return GetResponse(data);
        }
        //public async Task<ServiceOutput> AddAsync(AddOnboardingChecklistConfigurationDto model)
        //{
        //    var entity = await Repository.GetAsync(x => x.Id == model.Id);
        //    if (entity == null)
        //    {
        //        var result = AddAsync(model);

        //        await Repository.AddAsync(entity);
        //        await UnitOfWork.CommitAsync();
        //        return GetResponse(true, "SUCCESS_01");
        //    }
        //    // in case its exist update it
        //    await Repository.UpdateAsync(entity);
        //    await UnitOfWork.CommitAsync();
        //    return GetResponse(true, "SUCCESS_02");
        //}

        public async Task<ServiceOutput> AddOnboardingConfig(AddOnboardingChecklistConfigurationDto model)
        {

            var isOnboardingNameAr = await Repository.Any(el => el.TaskNameAr == model.TaskNameAr);
            var isOnboardingNameEn = await Repository.Any(el => el.TaskNameEn == model.TaskNameEn);

            if (isOnboardingNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_34",false);
            }
            if (isOnboardingNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_35", false);
            }

            var result = await AddAsync(model);
            return GetResponse(result, "SUCCESS_09");
        }

        public async Task<ServiceOutput> UpdateOnboardingConfig(AddOnboardingChecklistConfigurationDto model)
        {
            var isOnboardingNameAr = await Repository.Any(x => x.TaskNameAr == model.TaskNameAr && x.Id != model.Id);
            var isOnboardingNameEn = await Repository.Any(x => x.TaskNameEn == model.TaskNameEn && x.Id != model.Id);

            if (isOnboardingNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_36", false);
            }
            if (isOnboardingNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_37", false);
            }

            var result = await UpdateAsync(model);
            return GetResponse(result, "SUCCESS_10");
        }
        public async Task<ServiceOutput> DeleteOnboardingConfig(Guid id)
        {
            var result = await DeleteAsync(id);
            return GetResponse(result, "SUCCESS_11");
        }

    }
}
