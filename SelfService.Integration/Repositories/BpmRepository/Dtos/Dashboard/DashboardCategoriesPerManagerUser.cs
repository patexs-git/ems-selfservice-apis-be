using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System.Collections.Generic;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardCategoriesPerManagerUser : BpmCommonResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Main_CategoryList
        {
            [JsonProperty("GUID")]
            private string GUID { get; set; }
            [JsonProperty("categoryName")]
            private string CategoryName { get; set; }
            [JsonProperty("categoryNameAR")]
            private string CategoryNameAr { get; set; }
            [JsonProperty("categoryKey")]
            private string CategoryKey { get; set; }

            public string Category
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? CategoryName
                : CategoryNameAr;
                }
            }
        }
        [JsonProperty("MainCategoryList")]
        public List<Main_CategoryList> MainCategoryList { get; set; }
    }
}
