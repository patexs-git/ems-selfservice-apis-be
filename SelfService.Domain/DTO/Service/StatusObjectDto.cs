namespace SelfService.Domain.DTO.Service
{
    public class StatusObjectDto
    {
        public long TotalCount { get; set; }
        public StatusBreakDownDto[] StatusBreakDown { get; set; }


    }

    public class StatusBreakDownDto
    {
        public string Name { get; set; }
        public long Count { get; set; }
    }
}
