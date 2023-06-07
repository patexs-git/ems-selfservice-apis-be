using Microsoft.AspNetCore.Mvc;

namespace Youxel.Dtos.RequestAndResponse
{
    public class ErrorObjectResult : ObjectResult
    {
        public ErrorObjectResult(int statusCode, object error) : base(error)
        {
            this.StatusCode = statusCode;
        }
    }
}