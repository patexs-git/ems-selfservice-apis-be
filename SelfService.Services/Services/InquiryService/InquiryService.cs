using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using ListOfValues.Integration.DynamicMenuRepository.Dtos;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Services.Services.IRService;
using SelfService.Services.Services.UserServices;
using ServiceStack.Text;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.InquiryService
{
    public class InquiryService : ServiceResponse, IInquiryService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IUserCacheService _userCacheService;
        private readonly Dictionary<string, string> _apiHeaders = new Dictionary<string, string>();
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _Gazt_intr_Url;
        private readonly string _Remedy_Url;


        public InquiryService(IMapper mapper, IConfiguration configuration , IRestSharpContainer restSharpContainer , IUserCacheService userCacheService)
        {
            _mapper = mapper;
            _configuration = configuration;
            _restSharpContainer = restSharpContainer;
            _userCacheService = userCacheService;
            _clientId = _configuration["GAZTERPHeaders:X-IBM-Client-Id"];
            _clientSecret = _configuration["GAZTERPHeaders:X-IBM-Client-Secret"];
            _apiHeaders.Add("X-IBM-Client-Id", _clientId);
            _apiHeaders.Add("X-IBM-Client-Secret", _clientSecret);
            _Gazt_intr_Url = _configuration["GAZTMiddlewareServicesUrls:Gazt-BaseUrl"];
            _Remedy_Url = _configuration["GAZTMiddlewareServicesUrls:Remedy"];
        }

        public async Task<ServiceOutput> GetInquiryTopic(string userEmail)
        {
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, 0);
            string url = "";
            if (fullProfile.BusinessUnit == "Human Capital")
            {
                url = _Gazt_intr_Url + _Remedy_Url + "?fields=values(Service Categorization Tier 2,Tier 2_En,Service Categorization ID)&q=('Service Categorization Tier 1'=\"خدمات رأس المال البشري\" AND 'Selection'=\"Yes\" AND 'Status' =\"Enabled\")";
            }
            else
            {
                url = _Gazt_intr_Url + _Remedy_Url + "?fields=values(Service Categorization Tier 2,Tier 2_En,Service Categorization ID)&q=('Service Categorization Tier 1'=\"خدمات رأس المال البشري\" AND 'Selection'=\"Yes\" AND 'Status' =\"Enabled\"  AND 'Tier 2_En' != \"HRIS\")";
            }
            url = string.Format(url, "CFG:Service Catalog");
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<DynamicMenuResponseDto>(url, Method.GET, null, null, headers: _apiHeaders);
           
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetInquiry(string InquiryTopicValue)
        {
            string url = _Gazt_intr_Url + _Remedy_Url + $"?fields=values(Service Categorization Tier 3,Tier 3_En,Service Categorization ID)&q=('Service Categorization Tier 1'=\"خدمات رأس المال البشري\" AND 'Service Categorization Tier 2'=\"{InquiryTopicValue}\" AND 'Status' =\"Enabled\" )";
            url = string.Format(url, "CFG:Service Catalog");
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<DynamicMenuResponseDto>(url, Method.GET, null, null, headers: _apiHeaders);

            return GetResponse(result);
        }

    }
}
