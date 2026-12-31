using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace POC.Grpc.App.Application.Validations;

[AttributeUsage(AttributeTargets.Property)]
public sealed class BirthDateAttribute : ValidationAttribute, IClientModelValidator
{
    public override bool IsValid(object value) => value is not DateTime date || date.Date <= DateTime.Today;

    public void AddValidation(ClientModelValidationContext context)
    {
        // jquery-validation reads the limit from max, which also limits the calendar of the browser.
        context.Attributes["max"] = DateTime.Today.ToString("yyyy'-'MM'-'dd");
        context.Attributes["data-msg-max"] = ErrorMessage;
    }
}
