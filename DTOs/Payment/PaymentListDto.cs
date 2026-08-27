namespace ParkingAPI.DTOs.Payment;

public class PaymentListDto
{
    public int Id { get; set; }
    public string? TicketNumber { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentModeName { get; set; }
    public string? TransactionRef { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}