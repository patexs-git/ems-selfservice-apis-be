
namespace SelfService.Services.Services.SelfServicesService.Dto
{
  public  class GetServiceFormOutput
    {
        public object RequestForm { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCode { get; set; }
        public string serviceRequestPrefix { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceNameAr { get; set; }
        public string ParentCategoryNameEn { get; set; }
        public string ParentCategoryNameAr { get; set; }
        public string CategoryNameEn { get; set; }
        public string CategoryNameAr { get; set; }
    }
}
