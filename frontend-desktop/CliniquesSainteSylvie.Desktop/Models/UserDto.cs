namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record UserDto(
    int Id,
    string Name,
    string Email,
    string? Phone,
    string? AvatarUrl,
    bool IsActive,
    List<string> Roles,
    List<string> Permissions,
    DateTimeOffset CreatedAt);

public sealed record DesktopLoginResponse(UserDto Data, string Token);
