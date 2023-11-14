using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Youxel.EntityFramework;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;

namespace SelfService.CronJob.Jobs.JobVacancies
{
    public class JobVacancies : IJobVacancies
    {
        private readonly IEMSRepository _eMSRepository;

        private readonly IServiceScopeFactory scopeFactory;


        public JobVacancies(IEMSRepository eMSRepository, IServiceScopeFactory _scopeFactory)
        {
            _eMSRepository = eMSRepository;
            scopeFactory = _scopeFactory;

        }



        //public async void AddOrUpdateJobVacancies()
        //{
        //    System.Threading.Thread.Sleep(10000);
        //    List<JobVacanciesResponse> JobVacanciesLst = await _eMSRepository.getJobVacancies();

        //}

        public void ExecuteActionJobVacancies()
        {
            new Thread(
                async () =>
                {
                    using (var serviceScope = scopeFactory.CreateScope())
                    {
                        try
                        {
                            var uow = serviceScope.ServiceProvider.GetService<IUnitOfWork>();
                            var bpmRepository = serviceScope.ServiceProvider.GetService<IBpmRepository>();
                            var taskRepository = serviceScope.ServiceProvider.GetService<ITaskRepository>();
                            var jobVacancyRepository = serviceScope.ServiceProvider.GetService<IJobVacancyRepository>();
                            //RequestPendingOnId=EMSSystem
                            var AllEndPostingJob = await jobVacancyRepository.GetAllAsync(x => x.EndDatePosting.Value.Date < DateTime.Now.Date && x.RequestPendingOnId == new Guid("DD728325-6045-4D8C-A5D9-F4DED45028F2"));
                            foreach (var item in AllEndPostingJob)
                            {
                                    var task = await taskRepository.FirstOrDefaultAsync(a => a.RequestId == item.RequestId && !a.IsCompleted);
                                    if (task == null) 
                                        continue;

                                    var completeTaskBody = new CompleteTaskBody
                                    {
                                        TaskId = task.BpmTaskId,
                                        ProcessId = task.BpmProcessId.ToString(),
                                        ActionType = "Complete",
                                        UserAction = "APPROVE",
                                        AssignTo = "",
                                        CompletedBy = null,
                                        NextApproval = String.Empty,
                                        UserComment = String.Empty,
                                        payload = null
                                    };
                                    var bpmResult = await bpmRepository.CompleteTask(completeTaskBody, item.RequestOrder, null);
                                    if (bpmResult)
                                    {
                                        task.IsCompleted = true;
                                        task.CompletionDate = DateTime.UtcNow;
                                        await taskRepository.UpdateAsync(task);
                                        await uow.CommitAsync();
                                    }
                                
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }
                }
            ).Start();
        }
    }
}
