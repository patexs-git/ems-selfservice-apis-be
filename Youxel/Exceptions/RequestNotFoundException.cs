using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Exceptions
{
    public class RequestNotFoundException : YouxelException
    {
        public RequestNotFoundException(string requestId) : base($"Request with Id: {requestId} is not found ")
        {

        }

        public RequestNotFoundException(string requestId, Exception innerException) : base($"Request with Id: {requestId} is not found ", innerException)
        {

        }
    }
}
