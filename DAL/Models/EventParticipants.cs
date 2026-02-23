using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class EventParticipants
{
    public int participants_id { get; set; }//PK
    
    public bool? has_accepted { get; set; }
    public bool? is_manager { get; set; }
    
    public required int user_id { get; set; } //FK
    [ForeignKey(nameof(user_id))]
    public virtual User? User { get; set; }
    
    public  required int event_id { get; set; }//FK
    [ForeignKey(nameof(event_id))]
    public virtual Event? Event { get; set; }
    
}