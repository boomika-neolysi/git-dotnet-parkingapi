using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Payment;

public class PaymentUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    public int? RefTicketId { get; set; }
    
    [Range(0.01, double.MaxValue)]
    public decimal? Amount { get; set; }
    
    public int? RefRlmodeId { get; set; }
    
    [StringLength(200)]
    public string? TransactionRef { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}