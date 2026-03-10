using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API.Models.RequestModels;

public class UserRequestModel
{
    [JsonIgnore]
    public Guid Id { get; set; }
    public string? Name { get; set; }
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid hex color format.")]
    public string? Color { get; set; }
    [JsonIgnore]
    public bool IsAdmin { get; set; }
}
