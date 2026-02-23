using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class Items 
{
    
    public int item_id { get; set; }
    
    public required String name { get; set; }
    public required int amount { get; set; }
    
    public bool? is_optional { get; set; }
    public bool? has_accepted { get; set; }
    
    public  required int event_id { get; set; }
    [ForeignKey(nameof(event_id))]
    public virtual Event? Event { get; set; }
    
    // public required AssignedUserId {get; set;}
   
    
}