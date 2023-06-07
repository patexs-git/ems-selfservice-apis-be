using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SelfService.Integration.Repositories.SurveyRepository.Dto;


namespace SelfService.Integration.Repositories.SurveyRepository
{
   public interface ISurveyRepository
    {
        Task<SurveyResponseDto> SubmitSurvey(SurveyRequestDto dto);
    }
}
