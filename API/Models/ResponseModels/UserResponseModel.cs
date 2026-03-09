namespace API.Models.ResponseModels;

public class UserResponseModel
{
    /// <example>Joe Smith</example>
    public required string Name { get; set; }
    /// <example>Email@outlook.com</example>
    public required string Email { get; set; }
    /// <example>JS</example>
    public required string? Initials { get; set; }
    /// <summary>#DDA0DD</summary>
    public required string? Color { get; set; }
    /// <summary>True</summary>
    public bool IsAdmin { get; set; }
}