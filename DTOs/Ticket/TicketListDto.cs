namespace ParkingAPI.DTOs.Ticket;

public class TicketListDto
{
    public int Id { get; set; }
    public string? TicketNo { get; set; }
    public DateTime? InTime { get; set; }
    public DateTime? OutTime { get; set; }
    public string? VehicleNumber { get; set; }
    public string? ParkingZoneName { get; set; }
    public string? DriverName { get; set; }
    public decimal? FeeAmount { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}