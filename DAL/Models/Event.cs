using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public class Event : BaseEntity
{
    public required String Title { get; set; }
    public required String Description { get; set; }
    public required String Location { get; set; }
    
    public required DateTime StartDate { get; set; }
    public required DateTime EndDate { get; set; }
    
    public  int Capacity { get; set; }
    public  decimal PricePerPerson { get; set; }
    
    public bool? IsPrivate { get; set; }
    public bool? CanGuestsInvite { get; set; }
    
    [ForeignKey(nameof(user_id))]
    public  User? User { get; set; }
    public  int user_id { get; set; } //FK
    
}