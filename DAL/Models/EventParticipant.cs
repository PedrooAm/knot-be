using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class EventParticipant : BaseEntity
{
    public bool? HasAccepted { get; set; } 
    public bool IsManager { get; set; }
    
    public Guid UserId { get; set; } //FK
    public User? User { get; set; }
    public  Guid EventId { get; set; }//FK
    public Event? Event { get; set; }
    
}