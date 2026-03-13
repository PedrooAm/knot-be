namespace API.Models.RequestModels;

public class EventRequestModel
{
    /// <example>Jorge Birthday party</example>
    public string Title { get; set; }
    /// <example> Come celebrate Jorge 21º birthday with us</example>
    public string Description { get; set; }
    /// <example>Jockey Club Faro 21</example>
    public string Location { get; set; }
    /// <example>25/03/2025</example>
    public DateTime StartDate { get; set; }
    /// <example>26/03/2025</example>
    public DateTime EndDate { get; set; }
    /// <example>32</example>
    public int? Capacity { get; set; }
    /// <example>25€</example>
    public decimal PricePerPerson { get; set; }
    /// <example>True</example>
    public bool? IsPrivate { get; set; }
    /// <example>False</example>
    public bool? CanGuestsInvite { get; set; }
}