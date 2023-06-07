using System;
using System.Threading.Tasks;

namespace Youxel.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        TRepository GetRepository<TRepository>() where TRepository : IRepository;
        IRepository<Tb> GetRepositoryInstance<Tb>() where Tb : class;

        int Commit();
        Task<int> CommitAsync();

        void Rollback();
    }
}
