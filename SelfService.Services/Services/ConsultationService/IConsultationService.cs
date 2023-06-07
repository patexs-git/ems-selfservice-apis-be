using SelfService.Services.Services.ConsultationService.Dto;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.ConsultationService
{
    public interface IConsultationService
    {
        Task<ServiceOutput> AddConsultation(AddConsultationDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> UpdateConsultation(UpdateConsultationDto dto, string userEmail, Language languageCode);
        Task<ServiceOutput> GetConsultation(Guid requestId, string userId);
    }
}
