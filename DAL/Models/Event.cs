namespace DAL.Models;
public class Event : BaseEntity
{ 
    public required string Title { get; set; }
    public required string Description { get; set; }      
    public required string Location { get; set; }  
    public string? ImageUrl { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? Capacity { get; set; }
    public decimal? PricePerPerson { get; set; }
    public bool IsPrivate { get; set; }           
    public bool CanGuestsInvite { get; set; }   
    public Guid CreatorUserId { get; set; }
    public User? CreatorUser { get; set; }
    public ICollection<Item> Items { get; set; }
    public ICollection<EventParticipant> Participants { get; set; } 
}