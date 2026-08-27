namespace ParkingAPI.DTOs.Ticket;

public class ExitTicketResponseDto
{
    public int Id { get; set; }
    public string TicketNo { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    public TimeSpan Duration { get; set; }
    public string VehicleNo { get; set; } = string.Empty;
    public string ParkingZoneName { get; set; } = string.Empty;
    public decimal CalculatedFee { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal? RefundAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}