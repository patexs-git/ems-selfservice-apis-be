using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Exceptions
{
    public class YouxelException :Exception
    {
        public YouxelException():base()
        {

        }

        public YouxelException(string message) : base(message)
        {

        }
        public YouxelException(string message,Exception innerException) : base(message,innerException)
        {
            
        }
    }
}
