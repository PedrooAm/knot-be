namespace API.Models.RequestModels;

public class ParticipantRequestModel
{
    /// <example>dbd019be-37e3-45f4-100b-08de7dd3d531</example>
    public Guid UserId { get; set; }
    
    /// <example>true</example>
    public bool IsManager { get; set; }
}
