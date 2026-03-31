namespace DAL.Models;
public class EventParticipant : BaseEntity
{
    public bool? HasAccepted { get; set; } 
    public bool IsManager { get; set; }
    public Guid UserId { get; set; } 
    public  Guid EventId { get; set; }
    public User? User { get; set; }
    public Event? Event { get; set; } 
}