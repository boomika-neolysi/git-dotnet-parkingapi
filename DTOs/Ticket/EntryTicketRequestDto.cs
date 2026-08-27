using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Ticket;

public class EntryTicketRequestDto
{
    [Required]
    [StringLength(50)]
    public string VehicleNo { get; set; } = string.Empty;
    
    [Required]
    public int VehicleTypeId { get; set; }
    
    [Required]
    public int ParkingZoneId { get; set; }
    
    public int? DriverId { get; set; }
    
    // Optional driver info (used if DriverId not provided)
    public string? DriverName { get; set; }
    
    [Phone]
    public string? DriverPhoneNo1 { get; set; }
    
    public string? DriverPhoneNo2 { get; set; }
    public string? DriverDescription { get; set; }
    
    public int? DeviceId { get; set; }
    
    public int? UserId { get; set; }
    
    public string? EntryImageUrl { get; set; }
    
    public string? Notes { get; set; }
    
    public bool IsExempted { get; set; } = false;
    
    public int? ExemptedTypeId { get; set; }
    
    public int? ModeOfBillId { get; set; }
    
    // Prepaid fields
    public bool IsPrepaid { get; set; } = false;
    public decimal? PrepaidAmount { get; set; }
    public int? PrepaidModeOfBillId { get; set; }
    public string? PrepaidTransactionRef { get; set; }
    
    // Auto-calculated fields (from frontend)
    public int? TariffId { get; set; }
    public DateTime? EntryTime { get; set; }
}


// using System.ComponentModel.DataAnnotations;

// namespace ParkingAPI.DTOs.Ticket;

// public class TicketCreateDto
// {
//     public DateTime? InTime { get; set; }
//     public DateTime? OutTime { get; set; }
//     public bool IsAdjusted { get; set; }
//     public decimal? FeeAmount { get; set; }
//     public bool IsExempted { get; set; }
//     public string? Description { get; set; }
//     public string? TicketNo { get; set; }
//     public int? PrintCount { get; set; }
//     public string? Status { get; set; }
    
//     // Foreign keys
//     [Required]
//     public int RefVehicleMasterId { get; set; }
//     public int? RefParkingZoneMasterId { get; set; }
//     public int? RefTariffId { get; set; }
//     public int? RefDriverMasterId { get; set; }
//     public int? RefRlmodeOfBillId { get; set; }
//     public int? RefRlexemptedTypeId { get; set; }
// }