using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SLARequirementsConfigService
{
    public class SLARequirementsConfigService : CrudService<SLARequirementsConfigurations, EditSLARequirementsConfigDto, SLARequirementsConfigDto>, ISLARequirementsConfigService
    {
        #region fields

        private readonly ILogger<SLARequirementsConfigService> _logger;
        private readonly IEMSRepository _emsRepository;

        #endregion fields
        public SLARequirementsConfigService(IServiceBaseParameter<SLARequirementsConfigurations, Guid?> parameters,
        ILogger<SLARequirementsConfigService> logger, IEMSRepository emsRepository) : base(parameters)
        {
            _logger = logger;
            _emsRepository = emsRepository;
        }
        public async Task<ServiceOutput> EditSLARequirementsConfig(EditSLARequirementsConfigDto model)
        {
            #region New SLA .. commented code pending on BPM integration
            //try
            //{
            //    // new
            //    var rootObject = JsonConvert.DeserializeObject<RootObject>(model.SLARequirementDetails);

            //    //the best practice is SingleOrDefault but it is limitation from Youxl
            //    var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);

            //    // old
            //    var oldEntityObjects = JsonConvert.DeserializeObject<RootObject>(oldEntity.SLARequirementDetails);

            //    foreach (var req in rootObject.sLARequirementsTem)
            //    {
            //        var ConfigSLAForProcessRequest = new ConfigureSLAForProcessBody
            //        {
            //            ConfigureSLAForProcessRequest = new ConfigureSLAForProcessRequest
            //            {
            //                ConfigType = "INSERT",
            //                Body = new body
            //                {
            //                    ModelID = "EMSInternalVacanciesProcess/EMSInternalVacancies",
            //                    TaskTypeID = "9E95F1A4-A7E3-E5F0-2050-6ED733EEF77D",
            //                    TaskTypeName = "ManagerIT",
            //                    StepID = "S532",
            //                    StepLabel = "HR Business Partner",
            //                    SLAInHours = "1",
            //                    SLAActions = "Email_Notification",
            //                    SLAEscalationInHours = "2",
            //                    SLAEscalationActions = "Email_Notification",
            //                    MaxReminderCount = "1",
            //                    MaxEscalationCount = "",
            //                    IsEnabled = "true",
            //                    BusinessService = "EMSInternalVacancyManagement",
            //                    BusinessServiceAr = "EMSInternalVacancyManagement",
            //                    FormCode = "IVM",
            //                    PendingOn = "EMSHRBusinessPartner",
            //                    PendingOnAr = "EMSHRBusinessPartner",
            //                    SLAEscalationFocalPoint = "diwandemoc@zatca.gov.sa,diwandemob@zatca.gov.sa",
            //                    System = "EMS"
            //                }
            //            }
            //        };

            //        var result = await _emsRepository.ConfigurationSLAForProcess(ConfigSLAForProcessRequest);
            //    }

            //    var entityDto = new EditSLARequirementsConfigDto
            //    {
            //        Id = oldEntity.Id,
            //        ModifiedDate = DateTime.Now,
            //        SLARequirementDetails = oldEntity.SLARequirementDetails,
            //        IsDeleted = true
            //    };

            //    //await UpdateAsync(entityDto);

            //    //var result = await AddAsync(model);
            //    return GetResponse(null, "SUCCESS_15");

            //}
            //catch (Exception ex)
            //{

            //    return GetResponse(null, "ERR_INT_01", false);
            //}
            #endregion

            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditSLARequirementsConfigDto
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    SLARequirementDetails = oldEntity.SLARequirementDetails,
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

        public async Task<ServiceOutput> GetAllSLARequirementsConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<SLARequirementsConfigurations, SLARequirementsConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
    public class Activity
    {
        public string id { get; set; }
        public string nameAr { get; set; }
        public string nameEn { get; set; }
    }

    public class RequirementDetails
    {
        public Activity activity { get; set; }
        public Activity activityOwner { get; set; }
        public Activity escalTo { get; set; }
        public int timeInWorkDay { get; set; }
        public bool isActive { get; set; }
    }

    public class RootObject
    {
        public List<RequirementDetails> sLARequirementsTem { get; set; }
    }
}
