namespace ParkingAPI.DTOs.Ticket;

public class EntryTicketResponseDto
{
    public int Id { get; set; }
    public string TicketNo { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public string VehicleNo { get; set; } = string.Empty;
    public string? VehicleType { get; set; }
    public string ParkingZoneName { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
    public bool IsExempted { get; set; }
    public decimal? PrepaidAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int AvailableSpots { get; set; }
}