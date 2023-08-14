using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapMobilityFillVacancyCandidates()
        {
            CreateMap<EMSMobilityFillVacancyCandidate, GetCandidatesVacancyResponse>().ReverseMap();
            CreateMap<EMSMobilityFillVacancyCandidate, GetCandidateDetialsRespons>().ReverseMap();
        }
    }
}
