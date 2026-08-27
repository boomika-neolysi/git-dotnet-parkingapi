using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("PaymentAdjustments")]
public class PaymentAdjustment : BaseEntity
{
    public int? RefTicketId { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? AdjustedAmount { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? PurchasedAmount { get; set; }
    
    [StringLength(200)]
    public string? PurchaseRefNo { get; set; }
    
    public int? RefRlmodeOfPaymentId { get; set; }
    public string? Description { get; set; }
    
    [ForeignKey(nameof(RefTicketId))]
    public virtual Ticket? Ticket { get; set; }
    
    [ForeignKey(nameof(RefRlmodeOfPaymentId))]
    public virtual Referencelist? PaymentMode { get; set; }
}
