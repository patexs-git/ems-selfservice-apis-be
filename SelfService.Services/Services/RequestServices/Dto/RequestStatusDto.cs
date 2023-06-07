using Youxel.Entities;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class RequestStatusDto : BaseEntity<int>
    {
        public string Name { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }
        public virtual RequestStatusDto Parent { get; set; }
    }
}