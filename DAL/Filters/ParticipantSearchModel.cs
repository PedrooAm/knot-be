using DAL.Models;

namespace DAL.Filters;

public class ParticipantSearchModel : BaseSearchModel<EventParticipant>
{
    [ContainsSearch]
    public Guid? EventId { get; set; }
    [ContainsSearch]
    public Guid? UserId { get; set; }
    public bool? HasAccepted { get; set; }
    public bool? IsManager { get; set; }
    
    
}