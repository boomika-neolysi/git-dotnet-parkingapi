using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Refund;

public class RefundUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? AmountPaid { get; set; }
    
    public DateTime? Time { get; set; }
    
    [StringLength(500)]
    public string? Purpose { get; set; }
    
    [StringLength(50)]
    public string? Mode { get; set; }
    
    public string? Description { get; set; }
    
    public int? RefTicketId { get; set; }
    public bool? IsActive { get; set; }
}