using Microsoft.Extensions.Configuration;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Repositories.TemplateRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Helpers.HttpClientHelper.InternalHelper;

namespace SelfService.Integration.Repositories.TemplateRepository
{
    public class TemplateRepository : ITemplateRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IInternalHttpClient _internalHttpClient;
        private readonly MicroServicesUrls _microServicesUrls;
        public TemplateRepository(IInternalHttpClient internalHttpClient,
            IConfiguration configuration, MicroServicesUrls microServicesUrls)
        {
            _configuration = configuration;
            _microServicesUrls = microServicesUrls;
            _internalHttpClient = internalHttpClient;
        }


        public async Task<string> GetTemplateAsString(TemplateGenerateDto templateGenerateDto, Language languageCode)
        {
            var _userName = _configuration["BasicAuth:UserName"];
            var _password = _configuration["BasicAuth:Password"];
            var url = _microServicesUrls.GetTemplateAsString;
            var result = await _internalHttpClient
                .ReturnPostWithBasicAuth<TemplateResponseDto, TemplateGenerateDto>(url, templateGenerateDto, _userName, _password, languageCode);

            return result.result;
        }
        public async Task<string> GetTemplateAsBase64(TemplateGenerateDto templateGenerateDto, Language languageCode)
        {
            var _userName = _configuration["BasicAuth:UserName"];
            var _password = _configuration["BasicAuth:Password"];
            var url = _microServicesUrls.GetTemplateAsBase64;
            var result = await _internalHttpClient
                .ReturnPostWithBasicAuth<TemplateResponseDto, TemplateGenerateDto>(url, templateGenerateDto, _userName, _password, languageCode);

            return result.result;
        }

        public async Task<string> GenerateHtmlAsPdfBase64(htmlDto dto, Language languageCode)
        {
            var _userName = _configuration["BasicAuth:UserName"];
            var _password = _configuration["BasicAuth:Password"];
            var url = _microServicesUrls.GenerateHtmlAsPdfBase64;
            var result = await _internalHttpClient
                .ReturnPostWithBasicAuth<TemplateResponseDto, htmlDto>(url, dto, _userName, _password, languageCode);

            return result.result;
        }

    }
}