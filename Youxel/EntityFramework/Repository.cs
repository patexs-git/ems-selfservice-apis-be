using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace Youxel.EntityFramework
{
    public class Repository<TEntity>: EfBaseRepository<TEntity,Guid>, IRepository<TEntity> where TEntity:class
    {
        public Repository(DbContext dbContext):base (dbContext)
        {

        }
    }
}
