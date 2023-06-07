using SelfService.Entities.Entities;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TasksService.Dto.Bpm;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapTaskAttachment()
        {
            CreateMap<TaskAttachment, AddBpmTaskAttachmentDto>();

            CreateMap<AddBpmTaskAttachmentDto, TaskAttachment>();

            CreateMap<TaskAttachment, AddTaskAttachmentDto>()
                .ReverseMap();

            CreateMap<TaskAttachment, TaskAttachmentDto>()
                .ReverseMap();
        }
    }
}
