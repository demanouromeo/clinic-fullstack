namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record StaffDto(
    int Id,
    string Name,
    List<string> Roles);
