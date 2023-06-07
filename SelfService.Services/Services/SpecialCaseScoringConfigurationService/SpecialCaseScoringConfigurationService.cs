using Microsoft.Extensions.Configuration;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SpecialCaseScoringConfigurationService
{
    public class SpecialCaseScoringConfigurationService :
        CrudService<SpecialCaseScoringConfiguration, AddSpecialCaseScoringConfigurationDto, SpecialCaseScoringConfigurationDto>,
        ISpecialCaseScoringConfigurationService
    {
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        public SpecialCaseScoringConfigurationService(
            IServiceBaseParameter<SpecialCaseScoringConfiguration, Guid?> parameters,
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
        public async Task<ServiceOutput> GetAllAsync(bool disableTracking = false)
        {
            var query = await Repository.GetAllAsync();

            var data =
                Mapper.Map<IEnumerable<SpecialCaseScoringConfiguration>, IEnumerable<SpecialCaseScoringConfigurationDto>>(
                    query);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetAllSpecialCaseScoringConfigurationRequest(SpecialCircuTrasnferReqFilter filter)
        {
            var query = Repository.GetAll()
                .Where(el => el.CaseCategoryNameEn != null && el.CaseCategoryNameAr != null)
                .OrderByDescending(el => el.CreatedDate).Skip(filter.Skip).Take(filter.Take).ToList();
            var totalCount = Repository.GetAll().Count();

            var data =
                 Mapper.Map<IEnumerable<SpecialCaseScoringConfiguration>, IEnumerable<SpecialCaseScoringConfigurationDto>>(
                     query);

            return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / filter.Take)));
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var query = (await Repository.FindAllAsync(x => x.Id == id)).First();

            var data = Mapper.Map<SpecialCaseScoringConfiguration, SpecialCaseScoringConfigurationDto>(query);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> AddSpecialCaseScoring(AddSpecialCaseScoringConfigurationDto model)
        {

            var isSpecialCaseScoringNameAr = await Repository.Any(el =>  el.CaseCategoryNameAr == model.CaseCategoryNameAr);
            var isSpecialCaseScoringNameEn = await Repository.Any(el =>el.CaseCategoryNameEn == model.CaseCategoryNameEn);

            if (isSpecialCaseScoringNameAr)
            {
                  return GetResponse(null, "ERR_Data_Insert_Before_34", false);
            }
            if (isSpecialCaseScoringNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_35", false);
            }
            var result = await AddAsync(model);
            return GetResponse(result, "SUCCESS_09");
        }
        public async Task<ServiceOutput> DeleteSpecialCaseScoring(Guid id)
        {
            var result = await DeleteAsync(id);
            return GetResponse(result, "SUCCESS_11");
        }

        // when add-->  UpdateSpecialCaseScoringConfigurationDto not update ?! 
        public async Task<ServiceOutput> UpdateSpecialCaseScoring(AddSpecialCaseScoringConfigurationDto model)
        {
            bool isSpecialCaseScoringNameAr = await Repository.Any(el =>el.CaseCategoryNameAr == model.CaseCategoryNameAr && el.Id != model.Id);
            bool isSpecialCaseScoringNameEn = await Repository.Any(el => el.CaseCategoryNameEn == model.CaseCategoryNameEn && el.Id != model.Id );

            if (isSpecialCaseScoringNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_36", false);
            }
            if (isSpecialCaseScoringNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_37", false);
            }
            var result = await UpdateAsync(model);
            return GetResponse(result, "SUCCESS_10");
        }
    }
}
