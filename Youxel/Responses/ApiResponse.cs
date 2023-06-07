using Youxel.BaseServices.Models;
using Youxel.BusinessMessages;

namespace Youxel.Responses
{
    public class ApiResponse
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public object Result { get; set; }

        public ApiResponse(ServiceOutput serviceOutput)
        {
            Result = serviceOutput.Result;
            Success = true;
            Message =serviceOutput.Success ?  GetSuccessMessage(serviceOutput.MessageCode) : GetErrorMessage(serviceOutput.MessageCode);
        }

        private string GetSuccessMessage(string successCode)
        {
            return SystemMessages.GetSuccessMessage(successCode);
        }
        private string GetErrorMessage(string errorCode)
        {
            return SystemMessages.GetErrorMessage(errorCode);
        }
    }
}

  
