using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Clinic.Core.Constants;
using Microsoft.AspNetCore.Http;

namespace Clinic.Web.ApiClient
{
    public class ClinicApiTokenDelegatingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContext;

        public ClinicApiTokenDelegatingHandler(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext ?? throw new ArgumentNullException(nameof(httpContext));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _httpContext.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimType.Token)?.Value;

            request.Headers.Add("Authorization", $"Bearer {token}");

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}