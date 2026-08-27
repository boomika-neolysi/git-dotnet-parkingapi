using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Ticket;

public class TicketUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    public DateTime? InTime { get; set; }
    public DateTime? OutTime { get; set; }
    public bool? IsAdjusted { get; set; }
    public decimal? FeeAmount { get; set; }
    public bool? IsExempted { get; set; }
    public string? Description { get; set; }
    public string? TicketNo { get; set; }
    public int? PrintCount { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefVehicleMasterId { get; set; }
    public int? RefParkingZoneMasterId { get; set; }
    public int? RefTariffId { get; set; }
    public int? RefDriverMasterId { get; set; }
    public int? RefRlmodeOfBillId { get; set; }
    public int? RefRlexemptedTypeId { get; set; }
}