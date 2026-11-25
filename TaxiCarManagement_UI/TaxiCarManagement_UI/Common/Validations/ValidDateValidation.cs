
using System.ComponentModel.DataAnnotations;

namespace TaxiCarManagement_UI.Common.Validations;

public class ValidDateValidation
    : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        if (value is DateOnly date)
            return date != DateOnly.MinValue;

        return true;
    }
}