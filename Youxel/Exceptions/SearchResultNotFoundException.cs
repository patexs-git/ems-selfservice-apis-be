using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Exceptions
{
    public class SearchResultNotFoundException :YouxelException
    {
        public SearchResultNotFoundException():base("Result not found")
        {
                
        }
    }
}
