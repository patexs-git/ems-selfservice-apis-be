using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class MainServiceSummaryDto
    {
        public Guid MainCategoryId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class MainServiceSummaryResponseDto
    {
        public int TotalRequests { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
        public int Other { get; set; }
    }

    public class SubCategoryChart
    {
        public Guid CatId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int Count { get; set; }
    }
}
