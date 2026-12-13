using System.ComponentModel.DataAnnotations;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Base type for domain entities.
/// </summary>
public class BaseEntity
{

    /// <summary>
    /// Validates the entity using data annotation attributes
    /// (for example, <see cref="RequiredAttribute"/>, <see cref="RangeAttribute"/>, and <see cref="StringLengthAttribute"/>).
    /// </summary>
    /// <param name="entity">The entity instance to validate.</param>
    /// <returns>A successful result when validation passes; otherwise, a failed result containing the validation errors.</returns>
    protected static Result Validate(object entity)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(entity, serviceProvider: null, items: null);
        if (Validator.TryValidateObject(entity, context, results, validateAllProperties: true))
            return Result.Ok();

        var s = string.Join(Environment.NewLine, results);
        if (string.IsNullOrWhiteSpace(s))
            s = "The object is invalid.";
        return Result.Fail(s);
    }
}
