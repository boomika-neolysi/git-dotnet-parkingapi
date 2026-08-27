namespace ParkingAPI.DTOs.Ticket;

public class TicketSummaryDto
{
    public int Id { get; set; }
    public string TicketNo { get; set; } = string.Empty;
    public string VehicleNo { get; set; } = string.Empty;
    public string ParkingZone { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public decimal? FeeAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}