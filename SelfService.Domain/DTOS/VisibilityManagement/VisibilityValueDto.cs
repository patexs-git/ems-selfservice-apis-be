using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using SelfService.Entities.Enum;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTOS.VisibilityManagement
{
    public class VisibilityValueDto
    {
        #region Fields

        private string _visibilityValue;

        #endregion Fields

        #region Properties

        [JsonIgnore] public Guid ServiceId { get; set; }

        [SwaggerSchema("Code of Visibility")]
        [Required]
        public VisibilityManagementEnum VisibilityCode { get; set; }

        [SwaggerSchema("Value of visibility, Can be \"all\", one value")]
        [Required]
        [MinLength(1)]
        public string VisibilityValue
        {
            get => _visibilityValue;
            set => _visibilityValue = value?.Trim();
        }

        #endregion Properties
    }
}