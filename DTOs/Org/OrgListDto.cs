namespace ParkingAPI.DTOs.Org;

public class OrgListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Status { get; set; }
    public string? Logo { get; set; }  
    public string? HoldingName { get; set; }
    public string? LocationAddress { get; set; }
    public string? PlanTypeName { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}