using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Youxel.Extensions.Exceptions
{ /// <summary>
    /// 
    /// </summary>
    public class ErrorDetails
    {
        public ErrorDetails()
        {
            Success = false;
            Data = null;
        }

        public string Message { get; set; }
        public bool? Success { get; set; }
        public string ErrorCode { get; set; }
        public object Data { get; set; }
        public bool? IsActive { get; set; } = false;

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this , new JsonSerializerSettings {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
        }
    }
}
