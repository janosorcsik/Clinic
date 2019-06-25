using System.Net.Http;
using Clinic.Web.ApiClient;
using Clinic.Web.ApiClient.Interfaces;
using Clinic.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Westwind.AspNetCore.LiveReload;

namespace Clinic.Web
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();

            Configuration = builder.Build();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = _ => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddLiveReload(_ =>
            {
            });

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            }).AddCookie(x =>
            {
                x.LoginPath = new PathString("/Account/Login/");
                x.LogoutPath = new PathString("/Account/LogoutAsync/");
                x.AccessDeniedPath = new PathString("/Account/Login/");
            });

            services.AddHttpContextAccessor();

            services.AddTransient<ClinicApiTokenDelegatingHandler>();

            var appSettingsSection = Configuration.GetSection(nameof(AppConfig));
            services.Configure<AppConfig>(appSettingsSection);

            var appConfig = appSettingsSection.Get<AppConfig>();

            var container = services.BuildServiceProvider();

            services.AddHttpClient<IAuthorizationClient, AuthorizationClient>()
                .AddHttpMessageHandler(() => container.GetService<ClinicApiTokenDelegatingHandler>())
                .AddTypedClient(httpClient => BuildAuthorizationClient(httpClient, appConfig));

            services.AddMvc(config =>
            {
                var policy = new AuthorizationPolicyBuilder()
                .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .Build();

                config.Filters.Add(new AuthorizeFilter(policy));
            }).SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseLiveReload();

                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }

        private static IAuthorizationClient BuildAuthorizationClient(HttpClient httpClient, AppConfig appConfig) => new AuthorizationClient(httpClient) { BaseUrl = appConfig.ApiUrl };
    }
}
