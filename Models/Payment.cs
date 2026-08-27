using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Payments")]
public class Payment : BaseEntity
{
    [Required]
    public int RefTicketId { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }
    
    public int? RefRlmodeId { get; set; }
    
    [StringLength(200)]
    public string? TransactionRef { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }
    
    [ForeignKey(nameof(RefTicketId))]
    public virtual Ticket Ticket { get; set; } = null!;
    
    [ForeignKey(nameof(RefRlmodeId))]
    public virtual Referencelist? PaymentMode { get; set; }
}
