using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.PaymentAdjustment;

public class PaymentAdjustmentUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    public int? RefTicketId { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? AdjustedAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? PurchasedAmount { get; set; }
    
    [StringLength(200)]
    public string? PurchaseRefNo { get; set; }
    
    public int? RefRlmodeOfPaymentId { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}