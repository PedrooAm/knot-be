namespace API.Models.ResponseModels;

public class UserResponseModel
{
    /// <example>
    /// 699d9336-2ad6-4ab5-11ec-08de793cbd30
    /// </example>
    public Guid Id { get; set; }
    /// <example>
    /// Joe Smith
    /// </example>
    public required string Name { get; set; }
    /// <example>
    /// Email@outlook.com
    /// </example>
    public required string Email { get; set; }
    /// <example>
    /// JS
    /// </example>
    public required string? Initials { get; set; }
    /// <summary>
    /// #DDA0DD
    /// </summary>
    public required string? Color { get; set; }
    /// <summary>
    /// True
    /// </summary>
    public bool IsAdmin { get; set; }
}