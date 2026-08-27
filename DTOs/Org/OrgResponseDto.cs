namespace ParkingAPI.DTOs.Org;

public class OrgResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Status { get; set; }
    public string? Logo { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public OrgLocationDto? Location { get; set; }
    public OrgHoldingDto? Holding { get; set; }
    public OrgPlanTypeDto? PlanType { get; set; }
    public OrgUserDto? CreatedByUser { get; set; }
    public OrgUserDto? ModifiedByUser { get; set; }
}

public class OrgLocationDto
{
    public int Id { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public bool IsActive { get; set; }
}

public class OrgHoldingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}

public class OrgPlanTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class OrgUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}