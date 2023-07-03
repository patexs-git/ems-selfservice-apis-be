using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TemporaryAssignmentService
{
    public interface ITemporaryAssignmentService: ICrudService<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO, TemporaryAssignmentDTO>
    {
        Task<ServiceOutput> SaveConfigrations(TemporaryAssignmentDTO model);
        Task<ServiceOutput> GetConfigrations();
    }
}
