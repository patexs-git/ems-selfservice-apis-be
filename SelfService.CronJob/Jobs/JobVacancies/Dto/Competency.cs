using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.CronJob.Jobs.JobVacancies.Dto
{
   public class Competency
    {
        public int Id { get; set; }
        public string name { get; set; }
        public Maturity Maturity { get; set; }
    }
    public class Maturity
    {
        public string name { get; set; }
        public float value { get; set; }
    }
}
