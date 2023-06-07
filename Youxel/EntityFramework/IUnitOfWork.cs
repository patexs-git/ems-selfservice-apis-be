using System;
using System.Threading.Tasks;

namespace Youxel.EntityFramework
{
    public interface IUnitOfWork : IDisposable
    {
        TRepository GetRepository<TRepository>() where TRepository : IRepository;
        IRepository<Tb> GetRepositoryInstance<Tb>() where Tb : class;
        public IRepository<Tp> GetEntityRepository<Tp>() where Tp : class;
        int Commit();
        Task<int> CommitAsync();

        void Rollback();
    }
}
