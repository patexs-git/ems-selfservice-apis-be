using Youxel.Dtos;

namespace SelfService.Domain.DTO.Filter
{
    public class FilterDto
    {
        public string SearchCriteria { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string SkipToken { get; set; }
        public Options Option { get; set; }
    }
}
