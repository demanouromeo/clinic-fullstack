namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record ApiErrorResponse(
    string? Message,
    Dictionary<string, List<string>>? Errors);
