using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BusinessMessages;

namespace Youxel.Exceptions
{
    public class BusinessException : YouxelException
    {

        public BusinessException() : base($"ErrorCode: ERR_INT_01,{ GetErrorMessage("ERR_INT_01")}")
        {

        }
        public BusinessException(string errorCode) : base($"ErrorCode: {errorCode}, {GetErrorMessage(errorCode)}")
        {

        }

        public BusinessException(string errorCode, Exception innerException) : base($"ErrorCode: {errorCode}, {GetErrorMessage(errorCode)}", innerException)
        {

        }

        public static string GetErrorMessage(string errorCode)
        {
            return SystemMessages.GetErrorMessage(errorCode);
        }
    }
}
