using System;
using System.Security.Claims;
using System.Text;
using Clinic.Api.Entities;
using Clinic.Api.Services;
using Clinic.Core;
using Clinic.Core.Constants;
using Clinic.Core.Enums;
using Clinic.DAL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.Swagger;

namespace Clinic.Api.Helpers
{
    public static class StartupExtensions
    {
        public static void ConfigureAuthorization(this IServiceCollection services, IConfiguration configuration)
        {
            var appSettingsSection = configuration.GetSection(nameof(AppConfig));
            services.Configure<AppConfig>(appSettingsSection);

            var appconfig = appSettingsSection.Get<AppConfig>();

            var key = Encoding.ASCII.GetBytes(appconfig.SecretCode);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.AddAuthorization(AddPolicies);
        }

        public static void ConfigureSwagger(this IServiceCollection services) => services.AddSwaggerGen(options =>
                                                                               {
                                                                                   options.SwaggerDoc("v1", new Info { Title = "Clinic Api", Version = "v1" });
                                                                                   options.AddSecurityDefinition("oauth2", new ApiKeyScheme
                                                                                   {
                                                                                       Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
                                                                                       In = "header",
                                                                                       Name = "Authorization",
                                                                                       Type = "apiKey"
                                                                                   });
                                                                                   options.OperationFilter<SecurityRequirementsOperationFilter>();
                                                                               });

        public static void ConfigureDI(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserService, UserService>();
        }

        public static void ConfigureSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Clinic API"));
        }

        public static void AddPolicies(this AuthorizationOptions options)
        {
            foreach (var policyName in Enum.GetNames(typeof(Policy)))
            {
                options.AddPolicy(policyName, policy =>
                    policy.RequireAssertion(ctx => ctx.User.IsInRole(UserRole.SuperAdmin) || /*(ctx.User.IsInRole(UserRole.Admin) &&  ctx.User.)*/ ctx.User.HasClaim(policyName, true.ToString())));
            }
        }
    }
}
