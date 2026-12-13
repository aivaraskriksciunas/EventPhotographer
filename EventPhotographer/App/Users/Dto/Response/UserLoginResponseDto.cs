namespace EventPhotographer.App.Users.Dto.Response;

public class UserLoginResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public IEnumerable<string> Permissions { get; set; } = new List<string>();
}
