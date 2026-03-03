namespace API.Dtos;

public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Initials { get; set; }
    public string Color { get; set; }
    public bool IsAdmin { get; set; }
}