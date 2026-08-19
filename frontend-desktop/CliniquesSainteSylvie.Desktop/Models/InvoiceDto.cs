namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record InvoiceItemDto(
    int Id,
    int? ServiceId,
    string Description,
    int Quantity,
    int UnitPrice,
    int Total);

public sealed record PaymentDto(
    int Id,
    int InvoiceId,
    int Amount,
    string Method,
    string? Reference,
    DateTimeOffset PaidAt,
    UserDto? ReceivedBy);

public sealed record InvoiceDto(
    int Id,
    string InvoiceNumber,
    PatientDto? Patient,
    int PatientId,
    int? ConsultationId,
    int Subtotal,
    int Discount,
    int Total,
    int AmountPaid,
    int BalanceDue,
    string Status,
    List<InvoiceItemDto> Items,
    List<PaymentDto> Payments,
    DateTimeOffset CreatedAt);
