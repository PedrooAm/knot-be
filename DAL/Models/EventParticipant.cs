using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class EventParticipant : BaseEntity
{
    public bool? HasAccepted { get; set; }
    public bool? IsManager { get; set; }
    
    public required int UserId { get; set; } //FK
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
    
    public  required int EventId { get; set; }//FK
    [ForeignKey(nameof(EventId))]
    public virtual Event? Event { get; set; }
    
}