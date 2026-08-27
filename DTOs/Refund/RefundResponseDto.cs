namespace ParkingAPI.DTOs.Refund;

public class RefundResponseDto
{
    public int Id { get; set; }
    public decimal? AmountPaid { get; set; }
    public DateTime? Time { get; set; }
    public string? Purpose { get; set; }
    public string? Mode { get; set; }
    public string? Description { get; set; }
    public int? RefTicketId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public RefundTicketDto? Ticket { get; set; }
    public RefundUserDto? CreatedByUser { get; set; }
    public RefundUserDto? ModifiedByUser { get; set; }
}

public class RefundTicketDto
{
    public int Id { get; set; }
    public string? TicketNo { get; set; }
    public DateTime? InTime { get; set; }
    public string? Status { get; set; }
}

public class RefundUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}