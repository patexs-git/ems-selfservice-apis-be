using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess
{
    public class TerminateProcessRq{
    
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public TerminateProcessBody Body { get; set; }
    }
}
