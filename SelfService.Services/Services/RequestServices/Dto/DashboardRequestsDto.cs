using System.Collections.Generic;

namespace SelfService.Services.Services.RequestServices.Dto
{
  public  class DashboardRequestsDto
    {
        public int? TotalCount { get; set; }

      //  public Dictionary<string,int> CategoryRequests { get; set; }
        public List<CategoryRequestsDto> CategoryRequests { get; set; }
    }

  public class CategoryRequestsDto
    {
     

      public int Count { get; set; }
      public string CategoryName { get; set; }
      public string Ratio { get; set; }
  }
}
