using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Youxel.EntityFramework
{
    public class UnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
    {
        public DbContext Context { get; }

        private IServiceProvider _serviceProvider { get; set; }

        private Dictionary<Type, object> _repositories;
        private Dictionary<string, dynamic> _repositoriesDictionary;


        private IDbContextTransaction _transaction;

        public UnitOfWork(DbContext dbContext, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            Context = dbContext;
        }
        public IRepository<Tb> GetRepositoryInstance<Tb>() where Tb : class => new Repository<Tb>(Context);
        public IRepository<Tp> GetEntityRepository<Tp>() where Tp : class
        {
            _repositoriesDictionary ??= new Dictionary<string, dynamic>();
            var type = typeof(Tp).Name;
            if (_repositoriesDictionary.ContainsKey(type))
            {
                return (IRepository<Tp>)_repositoriesDictionary[type];
            }

            var repositoryType = typeof(Repository<Tp>);
            var repository = Activator.CreateInstance(repositoryType, Context);
            _repositoriesDictionary.Add(type, repository);
            return _repositoriesDictionary[type];
        }
        

        public TRepository GetRepository<TRepository>() where TRepository : IRepository
        {
            if (_repositories == null)
            {
                _repositories = new Dictionary<Type, object>();
            }

            var type = typeof(TRepository);

            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = _serviceProvider.GetService(typeof(TRepository));
            }

            return (TRepository)_repositories[type];
        }

        public int Commit()
        {
            int rows = 0;
            try
            {
                _transaction = Context.Database.BeginTransaction();

                rows = Context.SaveChanges();

                _transaction.Commit();
            }
            catch (Exception e)
            {

                _transaction.Rollback();
                throw e;
            }
            finally
            {
                _transaction.Dispose();
            }

            return rows;
        }

        public async Task<int> CommitAsync()
        {

            int rows = 0;

            try
            {
                _transaction = Context.Database.BeginTransaction();

                rows = await Context.SaveChangesAsync();

                _transaction.Commit();
            }
            catch(Exception e)
            {
                
                _transaction.Rollback();
                throw e;
            }
            finally
            {
                _transaction.Dispose();
            }

            return rows;
        }

        public void Rollback()
        {
            _transaction.Rollback();

            _transaction.Dispose();
        }

        public void Dispose()
        {
            Context.Dispose();
        }


    }
}
