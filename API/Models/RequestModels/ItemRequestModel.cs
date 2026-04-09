using System.ComponentModel.DataAnnotations;

namespace API.Models.RequestModels;

public class ItemRequestModel
{
    /// <example>Buy 5 bags of ice</example>
    [Required] 
    public required string Name { get; init; }

    [Range(1, int.MaxValue)]
    public int Amount { get; init; }

    /// <example>Ice for drinks. Buy it at your nearest supermarket.</example>
    public string? Description { get; init; }
    /// <example>11185966-c527-4b49-b3ed-08de81098450</example>
    public Guid? AssignedUserId { get; init; }
}