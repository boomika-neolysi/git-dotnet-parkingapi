namespace ParkingAPI.DTOs.Holding;

public class HoldingResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public HoldingLocationDto? Location { get; set; }
    public HoldingUserDto? CreatedByUser { get; set; }
    public HoldingUserDto? ModifiedByUser { get; set; }
}

public class HoldingLocationDto
{
    public int Id { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public bool IsActive { get; set; }
}

public class HoldingUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}