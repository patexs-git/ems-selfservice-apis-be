using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Services.Services.DelegationsService;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.InternalServices.TasksInternalService
{
    public class TasksInternalService : ITasksInternalService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IBpmRepository _bpmRepository;
        private readonly IDelegationsService _delegationsService;

        public TasksInternalService(ITaskRepository taskRepository, IBpmRepository bpmRepository, IDelegationsService delegationsService)
        {
            _taskRepository = taskRepository;
            _bpmRepository = bpmRepository;
            _delegationsService = delegationsService;
        }
        public async Task<IEnumerable<Entities.Entities.Task>> GetUserTasks(string userEmail)
        {
            var tasksIds = new List<string>();
            var users = new List<string> { userEmail };
            var bpmResponse = await _bpmRepository.GetBpmTasks(users, Language.En, null, null);
            if (bpmResponse.Item1?.Tasks != null)
                tasksIds.AddRange(bpmResponse.Item1.Tasks.Select(t => t.TaskId));

            //delegation
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail);
            if (delegationsUsers != null && delegationsUsers.Any())
            {
                foreach (var user in delegationsUsers)
                {
                    var delegationTasks = await _bpmRepository.GetDelegatedTasks(user);
                    if (delegationTasks != null)
                        tasksIds.AddRange(delegationTasks.TasksList.Select(t => t.TaskId));
                }
            }

            return await _taskRepository.FindAllAsync(t => tasksIds.Contains(t.BpmTaskId) && !t.IsCompleted);
        }
    }
}
