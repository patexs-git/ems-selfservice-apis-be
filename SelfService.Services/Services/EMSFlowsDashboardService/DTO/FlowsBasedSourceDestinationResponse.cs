using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedSourceDestinationResponse
    {
        public string PortId { get; set; }
        public string PortEn { get; set; }
        public string PortAr { get; set; }
        public int CountOfDes { get; set; }
        public int CountOfSrc { get; set; }
    }
    public class FlowsBasedPortDTO
    {
       
    }
    public class FlowsBasedSourcePortDTO
    {
        public string PortId { get; set; }
        public string PortEn { get; set; }
        public string PortAr { get; set; }
        public int countOfRequests { get; set; }
    }
    public class FlowsBasedDestinationPortDTO 
    {
        public string PortId { get; set; }
        public string PortEn { get; set; }
        public string PortAr { get; set; }
        public int countOfRequests { get; set; }
    }
}
