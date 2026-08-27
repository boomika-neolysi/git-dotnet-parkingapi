namespace ParkingAPI.DTOs.Ticket;

public class TicketSearchDto
{
    public string? TicketNo { get; set; }
    public string? VehicleNo { get; set; }
    public string? DriverPhoneNo { get; set; }
    public string? DriverName { get; set; }
    public int? ZoneId { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? IsExempted { get; set; }
}