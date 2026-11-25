
using System.ComponentModel.DataAnnotations;

namespace TaxiCarManagement_UI.Common.Validations;

public class MinimumAgeValidation
    : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        if (value is DateOnly date)
            return date < DateOnly.FromDateTime(DateTime.Today).AddYears(-18);

        return true;
    }
}