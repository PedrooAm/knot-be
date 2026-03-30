namespace API.Models.ResponseModels;
    public class ItemResponseModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public Guid EventId { get; set; }
        public Guid CreatorUserId { get; set; }
        public Guid? AssignedUserId { get; set; }

        public bool IsAccepted { get; set; } 
    }