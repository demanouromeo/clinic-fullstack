namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record ServiceDto(
    int Id,
    string Code,
    string Name,
    string? Category,
    int Price,
    bool IsActive);
