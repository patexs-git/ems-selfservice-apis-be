using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Youxel.Extensions.Swagger
{
    public class AddRequiredHeaderParameter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasAuthorize =
          context.MethodInfo.DeclaringType.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any()
          || context.MethodInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any();

            if (hasAuthorize)
            {
                operation.Responses.Add("401", new OpenApiResponse { Description = "Unauthorized" });
                operation.Responses.Add("403", new OpenApiResponse { Description = "Forbidden" });

            //    operation.Security = new List<OpenApiSecurityRequirement>
            //{
            //    new OpenApiSecurityRequirement
            //    {
            //        [
            //            new OpenApiSecurityScheme {Reference = new OpenApiReference
            //            {
            //                Type = ReferenceType.SecurityScheme,
            //                Id = "oauth2"}
            //            }
            //        ] = new[] { "access_as_user" }
            //    }
            //};

            }

            if (operation.Parameters == null)
            {
                operation.Parameters = new List<OpenApiParameter>();

            }

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "LanguageCode",
                In = ParameterLocation.Header,//"header",
                Schema = new OpenApiSchema { 
                    Type= "string",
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

            //operation.Parameters.Add(new OpenApiParameter
            //{
            //    Name = "stc-request-id",
            //    In = ParameterLocation.Header,//"header",
            //    Schema = new OpenApiSchema
            //    {
            //        Type = "string",
            //        Default = new OpenApiString(Guid.NewGuid().ToString())
            //    },
            //    Required = true,
            //}); 
        }
    }
}