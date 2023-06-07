using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using Youxel.BaseServices;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;


namespace SelfService.Services.Services.ITReceiveRequestConfigurationService
{
    public class ITReceiveRequestConfigurationService :
        CrudService<ITReceiveRequestConfiguration, AddITReceiveChecklistConfigurationDto, ITReceiveChecklistConfigurationDto>,
        IITReceiveRequestConfigurationService
    {
        //private readonly string _language;
        //private readonly MicroServicesUrls _urls;
        //private readonly ISelfServiceValidation _selfServiceValidation;
        //private readonly IConfiguration _configuration;
        //private readonly IUserCacheService _userCacheService;

        public ITReceiveRequestConfigurationService(
            IServiceBaseParameter<ITReceiveRequestConfiguration, Guid?> parameters
            //MicroServicesUrls urls,
            //ISelfServiceValidation selfServiceValidation,
            //IConfiguration configuration,
            //IUserCacheService userCacheService
            ) : base(parameters)
        {
            //_urls = urls;
            //_selfServiceValidation = selfServiceValidation;
            //_configuration = configuration;
            //_userCacheService = userCacheService;
            //_language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
        }
        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var query = (await Repository.FindAllAsync(x => x.Id == id)).First();

            var data = Mapper.Map<ITReceiveRequestConfiguration, ITReceiveChecklistConfigurationDto>(query);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> AddITReceiveRequestConfiguration(AddITReceiveChecklistConfigurationDto model)
        {

            var isRequestConfigurationNameAr = await Repository.Any(x => x.CaseCategoryNameAr == model.CaseCategoryNameAr);
            var isRequestConfigurationNameEn = await Repository.Any(x => x.CaseCategoryNameEn == model.CaseCategoryNameEn);
            if (isRequestConfigurationNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_34", false);
            }
            if (isRequestConfigurationNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_35", false);
            }
            var result = await AddAsync(model);
            return GetResponse(result, "SUCCESS_09");
        }

        public async Task<ServiceOutput> UpdateITReceiveRequestConfiguration(AddITReceiveChecklistConfigurationDto model)
        {
            var isITReceiveRequestNameAr = await Repository.Any(x => x.CaseCategoryNameAr == model.CaseCategoryNameAr && x.Id != model.Id);
            var isITReceiveRequestNameEn = await Repository.Any(x =>x.CaseCategoryNameEn == model.CaseCategoryNameEn && x.Id != model.Id);
           
            if (isITReceiveRequestNameAr)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_36",false);
            }
            if (isITReceiveRequestNameEn)
            {
                return GetResponse(null, "ERR_Data_Insert_Before_37", false);
            }

            var result = await UpdateAsync(model);
            return GetResponse(result, "SUCCESS_10");
        }


        public async Task<ServiceOutput> DeleteITReceiveRequestConfiguration(Guid id)
        {
            var result = await DeleteAsync(id);
            return GetResponse(result, "SUCCESS_11");
        }

        public async Task<ServiceOutput> GetAllITReceiveRequestItems(ITReceiveChecklistFilterRequestModel model)
        {
            //var (totalCount, data) = await Repository.FindPagedAsync(null, model.Skip, model.Take);
            var data =  Repository.GetAll()
                .Where(el => el.CaseCategoryNameEn != null && el.CaseCategoryNameAr != null)
                .OrderByDescending(el => el.CreatedDate).Skip(model.Skip).Take(model.Take).ToList();
            var totalCount = Repository.GetAll().Count();

            var mappedData =
                Mapper.Map<IEnumerable<ITReceiveRequestConfiguration>, IEnumerable<ITReceiveChecklistConfigurationDto>>(data);
            //return GetResponse(data);
            return GetPaginatedResponse(mappedData, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
        }

        //public Task<ServiceOutput> AddAsync(AddITReceiveRequestConfigurationDto model)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<ServiceOutput> AddListAsync(List<AddITReceiveRequestConfigurationDto> model)
        //{
        //    throw new NotImplementedException();
        //}

    }
}
