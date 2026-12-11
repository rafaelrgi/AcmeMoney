using System.ComponentModel.DataAnnotations;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Base type for domain entities.
/// </summary>
public class BaseEntity
{
    //TODO: use this code or remove it?
    // public bool IsDeleted { get => DeletedAt != null; }
    // public DateTime CreatedAt { get; set; }
    // public DateTime? UpdatedAt { get; set; }
    // public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Validates the entity using data annotation attributes
    /// (for example, <see cref="RequiredAttribute"/>, <see cref="RangeAttribute"/>, and <see cref="StringLengthAttribute"/>).
    /// </summary>
    /// <param name="entity">The entity instance to validate.</param>
    /// <returns>A successful result when validation passes; otherwise, a failed result containing the validation errors.</returns>
    public static Result Validate(object entity)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(entity, serviceProvider: null, items: null);
        if (Validator.TryValidateObject(entity, context, results, validateAllProperties: true))
            return Result.Ok();

        var s = string.Join(" \r\n", results);
        if (string.IsNullOrWhiteSpace(s))
            s = "The object is invalid.";
        return Result.Fail(s);
    }
}
