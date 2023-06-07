using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class MainServiceSummaryDto
    {
        public Guid MainCategoryId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class MainServiceSummaryDtoToBpm
    {
        [JsonProperty("mainCategoryId")]
        public string MainCategoryId { get; set; }
        [JsonProperty("fromDate")]
        public string FromDate { get; set; }
        [JsonProperty("toDate")]
        public string ToDate { get; set; }
    }
    public class MainServiceSummaryResponseDto
    {
        public int TotalRequests { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
        public int Other { get; set; }
    }

    public class SubCategoryChartFromBpm : BpmCommonResponse
    {
        //[JsonProperty("mainCategoryId")]
        //public Guid CatId { get; set; }
        public class DashboardOutput
        {
            [JsonProperty("nameEn")]
            public string NameEn { get; set; }
            [JsonProperty("nameAR")]
            public string NameAr { get; set; }
            [JsonProperty("count")]
            public int Count { get; set; }
        }
        public List<DashboardOutput> VPdashboard_Output { get; set; }
    }
    public class SubCategoryChart
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int Count { get; set; }
    }
}
