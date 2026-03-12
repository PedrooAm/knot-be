using System.ComponentModel.DataAnnotations;

namespace API.Models.RequestModels;
public class UserRequestModel
{   
    /// <example>Joe Smith</example>
    public string? Name { get; set; }
    
    /// <example>#FFFFFF</example>
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid hex color format.")]
    public string? Color { get; set; }
}
