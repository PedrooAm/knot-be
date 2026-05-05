using System.ComponentModel.DataAnnotations;

namespace API.Models.RequestModels;

public class EventRequestModel : IValidatableObject
{
    /// <example>Birthday Party</example>
    [Required(AllowEmptyStrings = false)]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <example>A fun celebration at the Jockey Club with music and catering.</example>
    [Required(AllowEmptyStrings = false)]
    public string Description { get; set; } = string.Empty;

    /// <example>Faro, Portugal</example>
    [Required(AllowEmptyStrings = false)]
    public string Location { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    
    /// <example>2026-06-15T18:00:00</example>
    [Required]
    public DateTime StartDate { get; set; }

    /// <example>2026-06-15T23:59:59</example>
    [Required]
    public DateTime EndDate { get; set; }

    /// <example>50</example>
    [Range(1, int.MaxValue)]
    public int? Capacity { get; set; }

    /// <example>25.50</example>
    [Range(0, double.MaxValue)]
    public decimal PricePerPerson { get; set; }

    /// <example>false</example>
    public bool IsPrivate { get; set; }

    /// <example>true</example>
    public bool CanGuestsInvite { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult(
                "EndDate must be on or after StartDate.",
                [nameof(EndDate), nameof(StartDate)]);
        }
    }
}
