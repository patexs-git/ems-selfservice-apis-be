using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Generic;

namespace Youxel.Extensions.Swagger
{
    public static class SwaggerExtension
    {
        //        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        //        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        public static void AddIJusoorSwaggerConfig(this IServiceCollection services, string xmlFilePath, string azureAdTenantId)
        {

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "My API",
                    Version = "v1"
                });

                //c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });


                c.IncludeXmlComments(xmlFilePath);
                c.OperationFilter<AddRequiredHeaderParameter>();
                c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows()
                    {

                        Implicit = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri($"https://login.microsoftonline.com/{azureAdTenantId}/oauth2/authorize"),
                            Scopes = new Dictionary<string, string>
                    {
                       //{"user_impersonation", "Access API"},
                        {"access_as_user", "Access API"}
                    }
                        }
                    }// "implicit",

                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" }
                        }, new[] { "access_as_user" }
                    }
                });

            });
        }

        public static void UseIjusoorSwaggerMiddleware(this IApplicationBuilder app, string swaggerClientId,
            string swaggerClientSecret, string azureAdClientId, string apiName, string endPoint)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.OAuthClientId(swaggerClientId);
                c.OAuthClientSecret(swaggerClientSecret);
                c.OAuthRealm(azureAdClientId);
                c.OAuthAppName("My API V1");
                c.OAuthScopeSeparator(" ");
                c.OAuthAdditionalQueryStringParams(new Dictionary<string, string>()
                    {{"resource", azureAdClientId}});

                c.SwaggerEndpoint(endPoint/*"/swagger/v1/swagger.json"*/, apiName);
            });
        }


        public static void UseIGAZTSwaggerMiddleware(this IApplicationBuilder app, string apiName, string endPoint)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                //c.OAuthClientId(swaggerClientId);
                //c.OAuthClientSecret(swaggerClientSecret);
                //c.OAuthRealm(azureAdClientId);
                c.OAuthAppName("My API V1");
                c.OAuthScopeSeparator(" ");
                //c.OAuthAdditionalQueryStringParams(new Dictionary<string, string>()
                //    {{"resource", azureAdClientId}});

                c.SwaggerEndpoint(endPoint/*"/swagger/v1/swagger.json"*/, apiName);
            });
        }

        public static void AddIGaztSwaggerConfig(this IServiceCollection services, string xmlFilePath)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "My API",
                    Version = "v1"
                });
                OpenApiSecurityScheme securityDefinition = new OpenApiSecurityScheme()
                {
                    Name = "Bearer",
                    BearerFormat = "JWT",
                    Scheme = "bearer",
                    Description = "Specify the authorization token.",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                };
                c.AddSecurityDefinition("jwt_auth", securityDefinition);

                // Make sure swagger UI requires a Bearer token specified
                OpenApiSecurityScheme securityScheme = new OpenApiSecurityScheme()
                {
                    Reference = new OpenApiReference()
                    {
                        Id = "jwt_auth",
                        Type = ReferenceType.SecurityScheme
                    }
                };
                OpenApiSecurityRequirement securityRequirements = new OpenApiSecurityRequirement()
                    {
                             {securityScheme, new string[] { }},
                        };
                c.AddSecurityRequirement(securityRequirements);
                c.IncludeXmlComments(xmlFilePath);
                c.OperationFilter<AddRequiredHeaderParameter>();
                
            });
        }

    }
}