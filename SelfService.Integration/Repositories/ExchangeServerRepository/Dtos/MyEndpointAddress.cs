using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Text;

namespace SelfService.Integration.Repositories.ExchangeServerRepository.Dtos
{
    public class MyEndpointAddress : EndpointAddress
    {
        public MyEndpointAddress(string uri) : base(uri)
        {
        }
    }
}
