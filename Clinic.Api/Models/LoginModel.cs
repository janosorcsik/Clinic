using System.ComponentModel.DataAnnotations;
using Clinic.Core.Attributes;
using Clinic.Core.Resources;

namespace Clinic.Api.Entities
{
    public class LoginModel
    {
        [ClinicRequired]
        [ClinicEmailAddress]
        [Display(Name = nameof(ClinicResource.Email), ResourceType = typeof(ClinicResource))]
        public string Email { get; set; }

        [ClinicRequired]
        [Display(Name = nameof(ClinicResource.Password), ResourceType = typeof(ClinicResource))]
        public string Password { get; set; }
    }
}
