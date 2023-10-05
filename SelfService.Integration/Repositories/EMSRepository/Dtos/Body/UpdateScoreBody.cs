using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class UpdateScoreBody
    {
        public List<UpdateScore> updateScore_Input { get; set; }
    }
    public class UpdateScore
    {
        public string Category { get; set; }
        public string Name_EN { get; set; }
        public string Score { get; set; }
    }
}
