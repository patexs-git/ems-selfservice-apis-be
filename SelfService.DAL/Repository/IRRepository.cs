using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
   public class IRRepository : Repository<IRRequest>, IIRRepository
    {
        public IRRepository(DbContext context) : base(context)
        {
        }
    }
}
