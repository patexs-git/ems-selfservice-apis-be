using System;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.CategoryService.Dto.Parameters
{
    public class CategoryFilter : MainFilter
    {
        public Guid? Id { get; set; }
        public Guid? ParentId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
