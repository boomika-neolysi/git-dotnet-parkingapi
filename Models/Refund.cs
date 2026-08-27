using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Refunds")]
public class Refund : BaseEntity
{
    [Column(TypeName = "decimal(10,2)")]
    public decimal? AmountPaid { get; set; }
    
    public DateTime? Time { get; set; }
    
    [StringLength(500)]
    public string? Purpose { get; set; }
    
    [StringLength(50)]
    public string? Mode { get; set; }
    
    public string? Description { get; set; }
    
    public int? RefTicketId { get; set; }
    
    [ForeignKey(nameof(RefTicketId))]
    public virtual Ticket? Ticket { get; set; }
}
