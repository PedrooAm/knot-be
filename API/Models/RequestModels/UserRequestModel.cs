using System.ComponentModel.DataAnnotations;
namespace API.Models.RequestModels;

public abstract class UserRequestModel
{
    public string? Name { get; set; }
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid hex color format.")]
    public string? Color { get; set; }
}