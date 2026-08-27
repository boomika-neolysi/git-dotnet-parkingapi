namespace ParkingAPI.DTOs.PaymentAdjustment;

public class PaymentAdjustmentListDto
{
    public int Id { get; set; }
    public string? TicketNumber { get; set; }
    public decimal? AdjustedAmount { get; set; }
    public decimal? PurchasedAmount { get; set; }
    public string? PurchaseRefNo { get; set; }
    public string? PaymentModeName { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}