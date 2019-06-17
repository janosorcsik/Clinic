using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using Clinic.Core.Resources;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Clinic.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public sealed class ClinicEmailAddressAttribute : ValidationAttribute, IClientModelValidator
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

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            var errorMessage = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
            MergeAttribute(context.Attributes, "data-val-email", errorMessage);
        }

        private void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}
