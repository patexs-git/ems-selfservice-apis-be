using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SelfService.Api.Extensions
{
    /// <summary>
    /// Swagger Header Parameters
    /// </summary>
    public class SwaggerRequiredHeaderParameter : IOperationFilter
    {
        /// <summary>
        /// Apply Swagger Header Parameters
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            ApplyVersioning(operation, context);

            if (operation.Parameters == null)
            {
                operation.Parameters = new List<OpenApiParameter>();

            }

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "LanguageCode",
                In = ParameterLocation.Header,//"header",
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new OpenApiString("En")
                },
                Required = true,
            });
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Platform",
                In = ParameterLocation.Header,//"header",
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new OpenApiString("Web")
                },
                Required = false,
            });

        }

        #region Private Methods

        private void ApplyVersioning(OpenApiOperation operation, OperationFilterContext context)
        {
            var apiDescription = context.ApiDescription;
            operation.Deprecated |= apiDescription.IsDeprecated();
            if (operation.Parameters == null)
            {
                return;
            }
            var parametersToRemove = operation.Parameters.Where(x => x.Name == "api-version").ToList();
            foreach (var parameter in parametersToRemove)
                operation.Parameters.Remove(parameter);

            foreach (var parameter in operation.Parameters)
            {
                var description = apiDescription.ParameterDescriptions.First(p => p.Name == parameter.Name);
                if (parameter.Description == null)
                {
                    parameter.Description = description.ModelMetadata?.Description;
                }

                parameter.Required |= description.IsRequired;
            }
        }

        #endregion Private Methods
    }
}
