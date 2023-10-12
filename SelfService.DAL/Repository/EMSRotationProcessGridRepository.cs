using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EMSRotationProcessGridRepository : Repository<EMSCandidateRotationExtension>, IEMSRotationProcessGridRepository
    {
        public EMSRotationProcessGridRepository(DbContext dbContext) : base(dbContext)
        {
        }
    }
}
