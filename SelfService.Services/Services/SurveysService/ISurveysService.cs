using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.Surveys;
using SelfService.Services.Services.SurveysService.Dto;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SurveysService
{
    public interface ISurveysService
    {
        Task<ServiceOutput> CreateSurvey(string requestId);
        Task<ServiceOutput> SurveyById(Guid SurveyId, Language language);
        Task<ServiceOutput> SubmitSurvey(SubmitDto Surveydto);
        Task<ServiceOutput> SurveyDetails(Guid SurveyId, Language languageCode);
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<SurveyFilter> filter);
        Task<ServiceOutput> GetSurveySatisfactionStatisticsAsync(SurveyFilter filter);
        Task<ServiceOutput> DeleteSurvey(Guid SurveyId);

    }
}
