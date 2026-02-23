namespace DAL.Models
{
    public class User : BaseEntity
    {
        public ICollection<Item>? Items { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required byte[] PasswordHash { get; set; }
        public required byte[] PasswordSalt { get; set; }
        
        public bool? IsAdmin { get; set; }
        
        public required string Initials  {get; set;}
        public required string Color { get; set; }
    }
}
