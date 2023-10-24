using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CronJobController : ControllerBase
    {
        private readonly IEmployeeJobVacanciesMatching _empMatch;

        /// <inheritdoc />
        public CronJobController(
            IEmployeeJobVacanciesMatching empMatch)
        {
            _empMatch = empMatch;
        }
        //[AllowAnonymous]
        //[HttpGet("job-cron")]
        //public void GetJobCron()
        //{
        //    _empMatch.MatchEmployeeForJobVacancy();
        //}
    }
    
}
