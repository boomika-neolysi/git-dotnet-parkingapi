namespace ParkingAPI.DTOs.PaymentAdjustment;

public class PaymentAdjustmentResponseDto
{
    public int Id { get; set; }
    public int? RefTicketId { get; set; }
    public decimal? AdjustedAmount { get; set; }
    public decimal? PurchasedAmount { get; set; }
    public string? PurchaseRefNo { get; set; }
    public int? RefRlmodeOfPaymentId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public PaymentAdjustmentTicketDto? Ticket { get; set; }
    public PaymentAdjustmentPaymentModeDto? PaymentMode { get; set; }
    public PaymentAdjustmentUserDto? CreatedByUser { get; set; }
    public PaymentAdjustmentUserDto? ModifiedByUser { get; set; }
}

public class PaymentAdjustmentTicketDto
{
    public int Id { get; set; }
    public string? TicketNo { get; set; }
    public DateTime? InTime { get; set; }
    public string? Status { get; set; }
}

public class PaymentAdjustmentPaymentModeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class PaymentAdjustmentUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}