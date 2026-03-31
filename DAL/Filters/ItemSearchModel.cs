using System;
using DAL.Models;

namespace DAL.Filters
{
    public class ItemSearchModel : BaseSearchModel<Item>
    {
        public Guid? EventId { get; set; }
        public Guid? AssignedUserId { get; set; }
        public bool? IsAccepted { get; set; }
        public Guid? CreatorUserId { get; set; }
        public string? Name { get; set; }
    }
}