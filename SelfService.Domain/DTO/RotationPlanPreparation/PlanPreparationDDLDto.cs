namespace SelfService.Domain.DTO.RotationPlanPreparation
{
    public class PlanPreparationDDLDto
    {
        public string Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }

        public PlanPreparationDDLDto(string id, string nameEn, string nameAr)
        {
            this.Id = id;
            this.NameEn = nameEn;
            this.NameAr = nameAr;
        }
    }
}
