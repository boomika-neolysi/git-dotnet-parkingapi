namespace ParkingAPI.DTOs.Common;

public class TicketQueryParameters : QueryParameters
{
    // Ticket-specific filters - ONLY for Ticket endpoints
    public string? TicketNo { get; set; }
    public string? VehicleNo { get; set; }
    public string? PhoneNo { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}