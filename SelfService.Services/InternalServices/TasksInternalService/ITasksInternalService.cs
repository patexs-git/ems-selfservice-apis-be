using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.TasksInternalService
{
    public interface ITasksInternalService
    {
        Task<IEnumerable<Entities.Entities.Task>> GetUserTasks(string userEmail);
    }
}
