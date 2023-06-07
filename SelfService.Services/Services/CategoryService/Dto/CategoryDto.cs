using System;
using Youxel.Entities;

namespace SelfService.Services.Services.CategoryService.Dto
{
    public class CategoryDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string ImageUrl { get; set; }
        public int NumberOfServices { get; set; }
        public bool IsDeleted { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public CategoryDto ParentCategory { get; set; }
    }
}
