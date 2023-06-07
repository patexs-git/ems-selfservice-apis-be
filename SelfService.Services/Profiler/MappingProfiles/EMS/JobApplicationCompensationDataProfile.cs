using SelfService.Domain.DTO.CompensationJobVacancyApplications;
using SelfService.Entities.Entities;




namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapJobApplicationCompensationData()
        {
           CreateMap<JobApplicationCompensationData, CompensationJobVacancyApplicationsSubmitRequest>().ReverseMap();


        }
    }
}
