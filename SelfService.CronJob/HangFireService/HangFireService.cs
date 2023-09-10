using Microsoft.Extensions.Configuration;
using Hangfire;
using SelfService.CronJob.Jobs.JobVacancies;
using SelfService.CronJob.Jobs.EmployeeProfile;
using SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching;
using System;
using System.Threading.Tasks;

namespace SelfService.CronJob.HangFireService
{
   public  class HangFireService
    {
        //private readonly IConfiguration _configuration;
        //private readonly string _hangFireCron;

        //public HangFireService(IConfiguration configuration)
        //{

        //    _configuration = configuration;
        //    _hangFireCron = _configuration["HangFire:HangFireCron"];

        //}

        //public  void AddOrUpdateJobVacancies()
        //{
        //    //0 01 * * * the job will run every day at 01 am.
        //     //RecurringJob.AddOrUpdate<IJobVacancies>(x => x.AddOrUpdateJobVacancies(), _hangFireCron);
        //     RecurringJob.AddOrUpdate<IJobVacancies>(x => x.AddOrUpdateJobVacancies(), _hangFireCron);
        //}
        //public  void AddOrUpdateEmployeeProfile()
        //{
        //    //0 01 * * * the job will run every day at 01 am.
        //    //RecurringJob.AddOrUpdate<IEmployeeProfile>(x => x.AddOrUpdateEmployeeProfile(), _hangFireCron);
        //    RecurringJob.AddOrUpdate<IEmployeeProfile>(x => x.AddOrUpdateEmployeeProfile(), _hangFireCron);
        //}

        //public void CallSmartMatchingEmployee()
        //{
        //    var jobVacanciesId = BackgroundJob.Enqueue<IJobVacancies>(x=>x.AddOrUpdateJobVacancies());
        //    var employeeProfilejobId = BackgroundJob.ContinueJobWith<IEmployeeProfile>(jobVacanciesId, x => x.AddOrUpdateEmployeeProfile());
        //    var matchEmployeeForJobId = BackgroundJob.ContinueJobWith<IEmployeeJobVacanciesMatching>(employeeProfilejobId, x => x.MatchEmployeeForJobVacancy());
        //    var sendEmailForEmpIsMatchlId = BackgroundJob.ContinueJobWith<IEmployeeJobVacanciesMatching>(matchEmployeeForJobId, x => x.SendEmailForEmpIsMatch());
        //    BackgroundJob.ContinueJobWith<IEmployeeJobVacanciesMatching>(sendEmailForEmpIsMatchlId, x => x. SendNotificatForEmpIsMatch()); // Third job will not be available until the second job completes.
        //}


        //public  void JobStart()
        //{
        //    //var jobId = BackgroundJob.Schedule<IJobVacancies>(x => x.AddOrUpdateJobVacancies(), TimeSpan.FromSeconds(5));
        //    //// var jobId = BackgroundJob.Enqueue(AddOrUpdateEmployeeProfile(), _hangFireCron); // First job is available immediate.
        //    //jobId = BackgroundJob.ContinueWith<IEmployeeProfile>(jobId, x => x.AddOrUpdateEmployeeProfile()); // Second job will not be available until the first job completes.
        //    //BackgroundJob.ContinueWith<IEmployeeJobVacanciesMatching>(jobId, x => x.MatchEmployeeForJobVacancy()); // Third job will not be available until the second job completes.

        //    //  var jobId = BackgroundJob.Enqueue<IJobVacancies>(x => x.AddOrUpdateJobVacancies());
        //    //0 01 * * * the job will run every day at 01 am.  "35 17 * * *"


        //    RecurringJob.AddOrUpdate("SmartMatchingEmployee",()=> CallSmartMatchingEmployee(), _hangFireCron);
           

        //    //  RecurringJob.AddOrUpdate<IJobVacancies>("fristjob",x => x.AddOrUpdateJobVacancies(), _hangFireCron) ;
          



        //    //RecurringJob.AddOrUpdate(
        //    //    job.desctiprion,
        //    //  () => job.startJob(),
        //    //  job.cron,
        //    //  _hangFireCron);

        //    //        BackgroundJob.ContinueJobWith(
        //    //jobId,
        //    //() => Console.WriteLine("Continuation!"));

        //}



        //public void ExecuteActionJobVacancies()
        //{

        //    RecurringJob.AddOrUpdate<IJobVacancies>( x => x.ExecuteActionJobVacancies(), _hangFireCron);

        //}




    }
}
