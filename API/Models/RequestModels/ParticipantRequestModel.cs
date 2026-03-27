namespace API.Models.RequestModels;

public class ParticipantRequestModel
{
    /// <example>email@outlook.com</example>
    public string? Email { get; set; }
    
    /// <example>true</example>
    public bool IsManager { get; set; }
}
