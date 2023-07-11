using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.LOV;
using SelfService.Entities.Consts;
using SelfService.Integration.Repositories.EDSRepository;
using SelfService.Services.Services.ExternalDataSharingService.Dto;
using SelfService.Services.Services.SavingDeductionService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.Services.ExternalDataSharingService
{
    public class ExternalDataSharingService : IExternalDataSharingService
    {
        private readonly IEDSRepository _eDSRepository;
        public ExternalDataSharingService(IEDSRepository eDSRepository)
        {
            _eDSRepository = eDSRepository;
        }

        public ExternaldataSharingFormDto PrepareExternalDataSharingDto(InitiateRequestDto[] payload)
        {
            var data = (payload[1].value[0]).ToString();

            return JsonConvert.DeserializeObject<ExternaldataSharingFormDto>(data);
        }
        public async Task<bool> IsValidLookupsAsync(ExternaldataSharingFormDto externaldataSharingFormDto, Language language)
        {

            List<ValueDto> entityTypes = await _eDSRepository.GetValuesByListCodeAsync(Constants.EDSEntityType, language.ToString());
            List<ValueDto> requestTypes = await _eDSRepository.GetValuesByListCodeAsync(Constants.EDSRequestType, language.ToString());
            List<ValueDto> reportDurations = await _eDSRepository.GetValuesByListCodeAsync(Constants.EDSReportDuration, language.ToString());
            List<ValueDto> edsBooleans = await _eDSRepository.GetValuesByListCodeAsync(Constants.EDSBoolean, language.ToString());

            if (!validateComboBox(entityTypes, externaldataSharingFormDto.entityType))
                return false;

            if (!validateComboBox(requestTypes, externaldataSharingFormDto.requestType))
                return false;

            if (!validateComboBox(reportDurations, externaldataSharingFormDto.reportDuration))
                return false;

            if (!validateComboBox(edsBooleans, externaldataSharingFormDto.isDataSharingAgreement))
                return false;

            if (!validateComboBox(edsBooleans, externaldataSharingFormDto.doesContainPersonalIdentifiable))
                return false;

            if (!validateComboBox(edsBooleans, externaldataSharingFormDto.doesRequesterRepresentDataManagement))
                return false;

            if (!validateComboBox(edsBooleans, externaldataSharingFormDto.isThereLegalJustification))
                return false;

            return true;
        }


        private bool validateComboBox(List<ValueDto> values, EDSCombo eDSCombo)
        {
            if (string.IsNullOrWhiteSpace(eDSCombo.text) || string.IsNullOrWhiteSpace(eDSCombo.key))
                return false;
            return validateLookUp(values, eDSCombo.text, eDSCombo.key);
        }

        private bool validateLookUp(List<ValueDto> values, string text, string key)
        {
            return values.Any(x => x.Text == text && x.Key == key);
        }

    }
}
