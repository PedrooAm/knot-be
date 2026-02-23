using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class Event  
{
    
    public int event_id { get; set; } //PK
    
    public required String title { get; set; }
    public required String description { get; set; }
    public required String location { get; set; }
    
    public required DateTime start_date { get; set; }
    public required DateTime end_date { get; set; }
    
    public required int capacity { get; set; }
    public required decimal price_per_person { get; set; }
    
    public bool? is_private { get; set; }
    public bool? can_guests_invite { get; set; }
    
    
    public required int user_id { get; set; } //FK
    
    [ForeignKey(nameof(user_id))]
    public virtual User? User { get; set; }
    
}