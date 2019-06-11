using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Web.Mvc;
using Clinic.Core.Resources;

namespace Clinic.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public sealed class ClinicEmailAddressAttribute : ValidationAttribute, IClientValidatable
    {
        public ClinicEmailAddressAttribute()
        {
            ErrorMessageResourceName = nameof(ClinicResource.WrongEmailFormat);
            ErrorMessageResourceType = typeof(ClinicResource);
        }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return false;
            }

            try
            {
                var mailAddress = new MailAddress((string)value);
                return mailAddress.Address == (string)value;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            var clientValidationRule = new ModelClientValidationRule
            {
                ErrorMessage = ErrorMessage,
                ValidationType = "email"
            };

            return new[] { clientValidationRule };
        }
    }
}
