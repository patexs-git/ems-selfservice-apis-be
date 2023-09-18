using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class UpdateScoreResponse
    {
        public updateEngineConfigOutput updateEngineConfigOutput { get; set; }
    }
    public class updateEngineConfigOutput
    {
        public int success { get; set; }
    }
}
