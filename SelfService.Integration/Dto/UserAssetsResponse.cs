using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Integration.Repositories.SurveyRepository.Dto;
using System.Collections.Generic;

namespace SelfService.Integration.Dto
{
    public class UserAssetsResponse
    {
        public string category { get; set; }
        public string type { get; set; }
        public string item { get; set; }
        public string modelNumber { get; set; }
        public string assetManufacturer { get; set; }
        public string serialNumber { get; set; }
        public string assetName { get; set; }
        public string assetShortDescription { get; set; }
        public string tagNnumber { get; set; }
        public string instanceID { get; set; }
    }
    
    public class UserAssetsResponseDto
    {
        public Header header { get; set; }
        public List<UserAssetsResponse> data { get; set; }
    }

   
}
