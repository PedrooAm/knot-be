namespace DAL.Models;
public class ItemService : BaseEntity
{
    public required String Name { get; set; }
    public  int Amount { get; set; }
    public bool IsOptional { get; set; }
    public bool? HasAccepted { get; set; }
    public  Guid EventId { get; set; }
    public Event Event { get; set; } 
    public  Guid CreatorUserId { get; set; }
    public  Guid? AssignedUserId {get; set;}
    public User? AssignedUser { get; set; }
    public User? CreatorUser { get; set; }
    
    
}