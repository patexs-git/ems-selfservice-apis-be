using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class UpdateScoreResponse
    {
        public updateEngineConfigOutput updateScore_Output { get; set; }
    }
    public class updateEngineConfigOutput
    {
        public string status { get; set; }
        public List<updated_scores> updated_scores { get; set; }
    }
    public class updated_scores
    {
        public string Category { get; set; }
        public string Name_EN { get; set; }
        public string newScore { get; set; }
    }
}
