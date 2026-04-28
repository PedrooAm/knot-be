namespace API.Models.ResponseModels;
public class ParticipantResponseModel
{
    public Guid UserId { get; set; }
    public bool? HasAccepted { get; set; }
    public bool IsManager { get; set; }
    
}
 