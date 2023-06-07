using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SelfService.DAL.DataContext;

namespace SelfService.DAL.Extensions
{
    public static class DbSetExtensions
    {
        public static EntityEntry<T> AddIfNotExists<T>(this DbSet<T> dbSet, T entity, Expression<Func<T, bool>> predicate = null) where T : class, new()
        {
            var exists = predicate != null ? dbSet.Any(predicate) : dbSet.Any();
            return !exists ? dbSet.Add(entity) : null;
        }

        public static async System.Threading.Tasks.Task AddIfNotExistsAsync<T>(this SelfServiceDbContext context, T entity, Expression<Func<T, bool>> predicate = null) where T : class
        {
            var exists = predicate != null ? await context.Set<T>().AnyAsync(predicate) : await context.Set<T>().AnyAsync();
            if (!exists)
            {
                await context.Set<T>().AddAsync(entity);
            }
        }

    }
}
