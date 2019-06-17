using System.ComponentModel.DataAnnotations;
using Clinic.Core.Attributes;
using Clinic.Core.Resources;

namespace Clinic.Web.Models
{
    public class LoginViewModel
    {
        [ClinicRequired]
        [ClinicEmailAddress]
        [Display(Name = nameof(ClinicResource.Email), ResourceType = typeof(ClinicResource))]
        public string Email { get; set; }

        [ClinicRequired]
        [Display(Name = nameof(ClinicResource.Password), ResourceType = typeof(ClinicResource))]
        public string Password { get; set; }

        public string ReturnUrl { get; set; }
    }
}
