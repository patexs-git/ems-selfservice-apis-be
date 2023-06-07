using System.Collections.Generic;
using System.Threading;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class DashboardCategorizedResponse
    {
        public class DashboardOutput
        {
            public string Count { get; set; }
            public string CategoryEn { get; set; }
            public string CategoryAr { get; set; }
            public string Ratio { get; set; }
            public string Category
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? CategoryEn
                : CategoryAr;
                }
            }
        }
        public List<DashboardOutput> Dashboard_Output { get; set; }
    }
}
