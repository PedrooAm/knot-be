using DAL.Models;

namespace DAL.Filters;

public class UserSearchModel : BaseSearchModel<User>
{
    [ContainsSearch]
    public string? Name { get; set; }

    [ContainsSearch]
    public string? Email { get; set; }

    public bool? IsAdmin { get; set; }
}

