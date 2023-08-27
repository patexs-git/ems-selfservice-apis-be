using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EmsRotationCandidateOriginalRepository : Repository<EmsRotationCandidateOriginal>, IEmsRotationCandidateOriginalRepository
    {
        public EmsRotationCandidateOriginalRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
