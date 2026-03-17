namespace API.Models.ResponseModels;

public class EventResponseModel
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? Capacity { get; set; }
    public int? PricePerPerson { get; set; }
    public bool? CanGuestsInvite { get; set; }
}