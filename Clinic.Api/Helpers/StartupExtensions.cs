using System;
using System.Text;
using Clinic.Api.Models;
using Clinic.Api.Services;
using Clinic.Core.Constants;
using Clinic.Core.Enums;
using Clinic.DAL.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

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

        public static void ConfigureDI(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();
            services.AddScoped<IUserService, UserService>();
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
