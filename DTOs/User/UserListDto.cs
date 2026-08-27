namespace ParkingAPI.DTOs.User;

public class UserListDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public string? OrgName { get; set; }
    public string? HoldingName { get; set; }
    public List<string> RoleNames { get; set; } = new();
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}