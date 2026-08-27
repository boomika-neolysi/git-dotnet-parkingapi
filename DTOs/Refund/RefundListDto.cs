namespace ParkingAPI.DTOs.Refund;

public class RefundListDto
{
    public int Id { get; set; }
    public string? TicketNumber { get; set; }
    public decimal? AmountPaid { get; set; }
    public DateTime? Time { get; set; }
    public string? Purpose { get; set; }
    public string? Mode { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}