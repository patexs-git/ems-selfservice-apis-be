using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class UpdateScoreBody
    {
        public string Category { get; set; }
        public string Name_EN { get; set; }
        public string Score { get; set; }
    }
}
