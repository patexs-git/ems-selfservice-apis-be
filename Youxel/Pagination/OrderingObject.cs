using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Youxel.Dtos;

namespace Youxel.Pagination
{
    public class OrderingObject<TEntity>
    {
        public Expression<Func<TEntity,object>> OrderBy { get; set; }

        public OrderingType OrderingType { get; set; }
    }
}
