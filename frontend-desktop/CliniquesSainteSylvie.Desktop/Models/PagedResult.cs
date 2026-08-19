namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record PaginationMeta(
    int CurrentPage,
    int LastPage,
    int PerPage,
    int Total,
    int? From,
    int? To);

public sealed record PagedResult<T>(
    List<T> Data,
    PaginationMeta Meta);
