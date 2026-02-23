using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class Item : BaseEntity
{
    public required String Name { get; set; }
    public required int Amount { get; set; }
    
    public bool? IsOptional { get; set; }
    public bool? HasAccepted { get; set; }
    
    public required int AssignedUserId {get; set;}
    
    [ForeignKey(nameof(EventId))]
    public Event? Event { get; set; }
    public  required int EventId { get; set; }
    
     
   
    
}