using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;


namespace SelfService.DAL.Repository
{
    public class TaskRepository : Repository<Entities.Entities.Task> , ITaskRepository
    {
        public TaskRepository( DbContext dbContext) : base(dbContext)
        {
        }
    }
}
