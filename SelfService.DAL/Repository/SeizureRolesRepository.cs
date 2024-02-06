using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.DAL.DataContext;
using System.Linq;
using System;
using SelfService.Domain.DTO;
using Youxel.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Helpers.Regex;
using Newtonsoft.Json;
using SelfService.Domain.DTO.Request;
using Microsoft.Extensions.Configuration;
using Youxel.Dtos.ChannelsGotTalentVoting;
using Youxel;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.DTO.Filter;
using Youxel.Dtos.UserManager;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Query;
using SelfService.Domain.DTO.EmsReport;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using SelfService.Domain.Helpers;

namespace SelfService.DAL.Repository
{
    public class SeizureRolesRepository : Repository<SeizureUsersRoles>, ISeizureRolesRepository
    {
        private DbContext _context;
        public SeizureRolesRepository(DbContext context) : base(context)
        {
            _context = context;

        }

    
    }
}
