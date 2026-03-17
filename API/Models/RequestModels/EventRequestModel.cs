namespace API.Models.RequestModels;

public class EventRequestModel
{
    /// <example>Jorge Birthday party</example>
    public required string Title { get; set; }
    /// <example> Come celebrate</example>
    public string? Description { get; set; }
    /// <example>Jockey Club Faro 21</example>
    public required string Location { get; set; }
    /// <example>2026-03-20T19:00:00</example>
    public DateTime StartDate { get; set; }
    /// <example>2026-03-20T23:00:00</example>
    public DateTime EndDate { get; set; }
    /// <example>32</example>
    public int? Capacity { get; set; }
    /// <example>25.00</example>
    public decimal PricePerPerson { get; set; }
    /// <example>true</example>
    public bool? IsPrivate { get; set; }
    /// <example>false</example>
    public bool? CanGuestsInvite { get; set; }
}