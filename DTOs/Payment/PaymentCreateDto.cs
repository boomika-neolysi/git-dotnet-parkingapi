using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Payment;

public class PaymentCreateDto
{
    [Required]
    public int RefTicketId { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
    
    public int? RefRlmodeId { get; set; }
    
    [StringLength(200)]
    public string? TransactionRef { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }
}