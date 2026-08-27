namespace ParkingAPI.DTOs.Payment;

public class PaymentResponseDto
{
    public int Id { get; set; }
    public int RefTicketId { get; set; }
    public decimal Amount { get; set; }
    public int? RefRlmodeId { get; set; }
    public string? TransactionRef { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public PaymentTicketDto? Ticket { get; set; }
    public PaymentPaymentModeDto? PaymentMode { get; set; }
    public PaymentUserDto? CreatedByUser { get; set; }
    public PaymentUserDto? ModifiedByUser { get; set; }
}

public class PaymentTicketDto
{
    public int Id { get; set; }
    public string? TicketNo { get; set; }
    public DateTime? InTime { get; set; }
}

public class PaymentPaymentModeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class PaymentUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}