using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Ticket;

public class ExitTicketRequestDto
{
    [Required]
    public int TicketId { get; set; }
    
    public int ExitDeviceId { get; set; }
    
    public int ExitUserId { get; set; }
    
    public DateTime? ExitTime { get; set; }
    
    // Calculated by frontend
    public decimal? CalculatedFee { get; set; }
    
    public int? ModeOfBillId { get; set; }
    
    public string? TransactionRef { get; set; }
    
    public string? Notes { get; set; }
}