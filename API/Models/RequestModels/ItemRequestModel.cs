using System.ComponentModel.DataAnnotations;

namespace API.Models.RequestModels;

public class ItemRequestModel
{
    /// <example>Buy 5 bags of ice</example>
    [Required] 
    public required string Name { get; init; }

    /// <example>Ice for drinks. Buy it at your nearest supermarket.</example>
    public string? Description { get; init; }

    /// <example>e8e8e4ba-5f56-4c10-b3f1-08de81098450</example>
    [Required]
    public required Guid EventId { get; init; }

    /// <example>11185966-c527-4b49-b3ed-08de81098450</example>
    public Guid? AssignedUserId { get; init; }
}