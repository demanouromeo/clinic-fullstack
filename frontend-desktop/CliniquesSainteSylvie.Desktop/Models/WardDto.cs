namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record WardDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    List<BedDto>? Beds)
{
    public string BedsSummary => $"{Beds?.Count(b => b.Status == "available") ?? 0}/{Beds?.Count ?? 0}";
}

public sealed record BedDto(
    int Id,
    WardDto? Ward,
    int WardId,
    string Code,
    string Status,
    string? Notes)
{
    public string DisplayLabel => Ward is null ? Code : $"{Code} ({Ward.Name})";
}
