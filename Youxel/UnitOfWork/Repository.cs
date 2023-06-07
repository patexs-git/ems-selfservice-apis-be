using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Youxel.UnitOfWork
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private DbContext _dbContext;
        private DbSet<T> _dbSet;

        public Repository(DbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public T Add(T entity)
        {
            var result = _dbSet.Add(entity);

            return result.Entity;
        }
        public async Task<T> AddAsync(T entity)
        {
            try
            {
                var result = await _dbSet.AddAsync(entity);
                return result.Entity;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        
        }
        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            try
            {
                _dbSet.AddRange(entities);

                return entities;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> AddRangeAsync(List<T> entities)
        {
            try
            {
                await _dbSet.AddRangeAsync(entities);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }


        }
        
        public void Delete(T entity)
        {
            var exist = _dbSet.Find(entity);

            if (exist == null)
            {
                throw new Exception("Entity not found");
            }

            _dbSet.Remove(exist);

        }
        public void Delete(object id)
        {
            var exist = _dbSet.Find(id);

            if (exist == null)
            {
                throw new Exception("Entity not found");
            }

            _dbSet.Remove(exist);

        }
        public void Remove(T entity)
        {

            _dbSet.Remove(entity);

        }
        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }
        public void Delete(Guid id)
        {
            var entity = _dbSet.Find(id);
            if (entity == null)
            {
                throw new Exception("Entity not Found");
            }
            _dbSet.Remove(entity);
        }

        public T Update(T entity)
        {

            var result = _dbSet.Update(entity);
            return result.Entity;
        }
        public async Task<T> UpdateAsync(T entity)
        {
            try
            {
                var updatedEntity = _dbContext.Set<T>().Update(entity); //This line is goes to catch error block
                updatedEntity.State = EntityState.Modified;
                return updatedEntity.Entity;
            }
            catch (Exception e)
            {
                throw new Exception("e");
            }
        }
        public async Task<bool> UpdateRangeAsync(IEnumerable<T> entities)
        {
                _dbSet.UpdateRange(entities);
                return await Task.FromResult(true);
        }
        
        public void Dispose()
        {
            _dbContext.Dispose();
        }
        
        public IQueryable<T> GetAll()
        {
            return _dbSet;
        }
        public async Task<IQueryable<T>> GetAllAsync()
        {
            return _dbSet;
        }
        public async Task<IQueryable<T>> GetAllAsync(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict);
        }
        
        public T GetIncluding(Expression<Func<T, object>> including, Expression<Func<T, bool>> filter)
        {
            return _dbSet.Include(including).Where(filter).AsNoTracking().FirstOrDefault();
        }

        public Task<T> GetIncludingAsync(Expression<Func<T, object>> including, Expression<Func<T, bool>> filter)
        {
            return _dbSet.Include(including).Where(filter).AsNoTracking().FirstOrDefaultAsync();
        }
        
        public T Get(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict).AsNoTracking().FirstOrDefault();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> predict)
        {
            return await _dbSet.Where(predict).AsNoTracking().FirstOrDefaultAsync();
        }

        public  long Count(Expression<Func<T, bool>> predict)
        {
            return  _dbSet.Where(predict).Count();
        }

        public async Task<long> CountAsync(Expression<Func<T, bool>> predict)
        {
            return await _dbSet.Where(predict).CountAsync();
        }

        public IQueryable<T> GetList(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict);
        }
        public async Task<List<T>> GetListAsync(Expression<Func<T, bool>> predict)
        {
            return await _dbSet.Where(predict).ToListAsync();
        }
        
        public IQueryable<T> GetAll(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict);
        }

        public IQueryable<T> GetListIncluding(Expression<Func<T, object>> including, Expression<Func<T, bool>> filter)
        {
            return _dbSet.Include(including).Where(filter);
        }
        public async Task<IQueryable<T>> GetListIncludingAsync(Expression<Func<T, object>> including, Expression<Func<T, bool>> filter)
        {
            return  _dbSet.Include(including).Where(filter);
        }
        
        public  IQueryable<T> GetListIncludingAsync(Expression<Func<T, object>> including)
        {
            return _dbSet.Include(including);
        }
        public async Task<T> GetIncludesAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> queryable = GetAll();
            foreach (Expression<Func<T, object>> includeProperty in includeProperties)
            {

                queryable = queryable.Include<T, object>(includeProperty);
            }
            var item = await queryable.Where(predicate).FirstOrDefaultAsync();
            return item;
        }

        public async Task<IEnumerable<T>> GetListIncludesAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> queryable = GetAll();
            foreach (Expression<Func<T, object>> includeProperty in includeProperties)
            {

                queryable = queryable.Include<T, object>(includeProperty);
            }
            var item = await queryable.Where(predicate).ToListAsync();
            return item;
        }
        
        /// <summary>
        /// Using function to to delete all data in table 
        /// </summary>
        /// <param name="sqlCommand"></param>
        /// <returns></returns>
        public async Task<bool> Truncate(string tableName)
        {
            try
            {
                var result = _dbContext.Database.ExecuteSqlCommand((string)$"TRUNCATE TABLE {tableName}");
                return result > 0;

            }
            catch(Exception ex)
            {
                throw ex;
            }

        }

    }
}
