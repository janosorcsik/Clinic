using System.ComponentModel.DataAnnotations;
using Clinic.Core.Resources;

namespace Clinic.Core.Attributes
{
    public sealed class ClinicRequiredAttribute : RequiredAttribute
    {
        public ClinicRequiredAttribute()
        {
            ErrorMessageResourceName = nameof(ClinicResource.Required);
            ErrorMessageResourceType = typeof(ClinicResource);
        }
    }
}
