using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class WithdrawRequestDto
    {
        [SwaggerSchema("Request Order Ex (CER-1000)")]
        public string RequestId { get; set; }
        [SwaggerSchema("Withdraw Comment")]
        public string Comment { get; set; }
    }
}
