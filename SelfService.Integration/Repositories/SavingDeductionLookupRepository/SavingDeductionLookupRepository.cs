using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.SAPRepository.Dto;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using ServiceStack;
using System.Net.Http;
using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Configuration;

namespace SelfService.Integration.Repositories.SavingDeductionLookupRepository
{
    public class SavingDeductionLookupRepository : ServiceResponse, ISavingDeductionLookupRepository
    {

        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;

        public SavingDeductionLookupRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration)
        {
            _restSharpContainer = restSharpContainer;
            _configuration = configuration;
        }

        public async Task<ServiceOutput> GetSavingBankRequestType(bool isArabic = true)
        {
            if (bool.Parse(_configuration["useFakeLookups"]))
            {
                return GetResponse(new List<MyData>() {
                    new MyData() { Id = "1", Label = isArabic? "إشتراك جديد" :"New"},
                    new MyData() { Id = "2", Label = isArabic? "تحديث نسبة الإدخار" :"Update the Ratio"},
                    new MyData() { Id = "3", Label = isArabic? "إيقاف مؤقت" :"Temporary Stop"},
                    new MyData() { Id = "4", Label = isArabic? "إنسحاب" :"Withdraw"},
                    new MyData() { Id = "5", Label = isArabic? "إكمال البرنامج" :"Continue in Program"}
                });
            }


            var url = _configuration["SavingDeductionLookupUrls:Urls:SavingBankRequestType"];
            var result = await GetAsync<SavingDeductionLookup>(url);

            if (result?.data != null)
                return GetResponse(result.data.Select(x => new MyData { Id = x.code, Label = isArabic ? x.arLabel : x.enLabel }).OrderBy(x => x.Id).ToList());
            return GetResponse(null);
        }

        public async Task<ServiceOutput> GetSavingBankRatioPercentage(bool isArabic = true)
        {
            if (bool.Parse(_configuration["useFakeLookups"]))
            {
                return GetResponse(new List<MyData>() {
                    new MyData() { Id = "1", Label = isArabic? "5%" :"5%"},
                    new MyData() { Id = "2", Label = isArabic? "6%" :"6%"},
                    new MyData() { Id = "3", Label = isArabic? "7%" :"7%"},
                    new MyData() { Id = "4", Label = isArabic? "8%" :"8%"},
                    new MyData() { Id = "5", Label = isArabic? "9%" :"9%"},
                    new MyData() { Id = "6", Label = isArabic? "10%" :"10%"}
                });

                //return GetResponse(new List<MyData>() { new MyData() { Id = "1", Label = "5%" }, new MyData() { Id = "2", Label = "6%" } });
            }
            var url = _configuration["SavingDeductionLookupUrls:Urls:SavingBankRatioPercentage"];
            var result = await GetAsync<SavingDeductionLookup>(url);

            if (result?.data != null)
                return GetResponse(result.data.Select(x => new MyData { Id = x.code, Label = isArabic ? x.arLabel : x.enLabel }).OrderBy(x => x.Id).ToList());
            return GetResponse(null);
        }
        public class MyData
        {
            public string Id { get; set; }
            public string Label { get; set; }
        }
        public async Task<ServiceOutput> GetSavingBankInvestment(bool isArabic = true)
        {
            if (bool.Parse(_configuration["useFakeLookups"]))
            {
                return GetResponse(new List<MyData>() {
                    new MyData() { Id = "1", Label = isArabic? "مستثمر" :"Investor"},
                    new MyData() { Id = "2", Label = isArabic? "غير مستثمر" :"Not Investor"}
                });
                //return GetResponse(new List<MyData>() { new MyData() { Id = "1", Label = "مستثمر" }, new MyData() { Id = "2", Label = "غير مستثمر" } });
            }
            var url = _configuration["SavingDeductionLookupUrls:Urls:SavingBankInvestment"];
            var result = await GetAsync<SavingDeductionLookup>(url);

            if (result?.data != null)
                return GetResponse(result.data.Select(x => new MyData{ Id = x.code, Label = isArabic ? x.arLabel : x.enLabel }).OrderBy(x => x.Id).ToList());
            return GetResponse(null);
        }

        public async Task<ServiceOutput> GetSavingBankReasonForWithdraw(bool isArabic = true)
        {
            if (bool.Parse(_configuration["useFakeLookups"]))
            {
                return GetResponse(new List<MyData>() {
                    new MyData() { Id = "1", Label = isArabic? "إستقالة" :"Resignation"},
                    new MyData() { Id = "2", Label = isArabic? "إنتهاء خدمة" :"Termination"},
                    new MyData() { Id = "3", Label = isArabic? "منسحب" :"Withdraw"}
                });
            }
            var url = _configuration["SavingDeductionLookupUrls:Urls:SavingBankReasonForWithdraw"];
            var result = await GetAsync<SavingDeductionLookup>(url);

            if (result?.data != null)
                return GetResponse(result.data.Select(x => new MyData { Id = x.code, Label = isArabic ? x.arLabel : x.enLabel }).OrderBy(x => x.Id).ToList());
            return GetResponse(null);
        }

        #region Private Helper Functions
        private IEnumerable<IConfigurationSection> GetAuthHeader()
        {
            var authorization = _configuration.GetSection("SavingDeductionLookupUrls:Authorization").GetChildren();
            return authorization;

        }

        private async Task<T> GetAsync<T>(string url)
        {
            // Create an instance of HttpClient
            using var client = new HttpClient();

            // Send a GET request to the URL and get the response
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var auth = GetAuthHeader();

            foreach (var item in auth)
            {
                if (item.Key != null && item.Value != null)
                    request.Headers.Add(item.Key, item.Value);
            }

            var response = await client.SendAsync(request);

            // Ensure the response is successful
            response.EnsureSuccessStatusCode();

            // Read the response content as a string
            var content = await response.Content.ReadAsStringAsync();

            // Deserialize the content to the specified type
            var result = JsonConvert.DeserializeObject<T>(content);

            // Return the result
            return result;
        }
        #endregion


    }

    public class Datum
    {
        public string id { get; set; }
        public string enLabel { get; set; }
        public string arLabel { get; set; }
        public string code { get; set; }
    }

    public class Header
    {
        public string requestID { get; set; }
        public Status status { get; set; }
    }

    public class SavingDeductionLookup
    {
        public Header header { get; set; }
        public List<Datum> data { get; set; }
    }

    public class Status
    {
        public string code { get; set; }
        public string description { get; set; }
    }

}
