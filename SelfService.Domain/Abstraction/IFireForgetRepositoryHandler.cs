using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface IFireForgetRepositoryHandler
    {
        void Execute(Func<IK9ConfigurationsRepository, Task> databaseWork);
    }
}
