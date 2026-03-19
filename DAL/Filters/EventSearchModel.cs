using System.ComponentModel.DataAnnotations;
using DAL.Models;

namespace DAL.Filters;

public class EventSearchModel : BaseSearchModel<Event>
{
    [ContainsSearch]
    public string? Title { get; set; }
    [ContainsSearch]
    public string? Description { get; set; }
    [ContainsSearch]
    public string? Location { get; set; }
    public bool? IsPrivate { get; set; }
    
}
